using AutoMapper;
using BibliotecaOnline.Application.DTOs;
using BibliotecaOnline.Application.ViewModels;
using BibliotecaOnline.Domain.Entities;
using BibliotecaOnline.Domain.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaOnline.API.Controllers.v1
{
    /// <summary>
    /// Controller para gerenciamento de gêneros
    /// </summary>
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public class GenerosController : ControllerBase
    {
        private readonly IGeneroRepository _generoRepository;
        private readonly IMapper _mapper;
        private readonly IValidator<GeneroCreateDto> _createValidator;
        private readonly IValidator<GeneroUpdateDto> _updateValidator;

        public GenerosController(
            IGeneroRepository generoRepository,
            IMapper mapper,
            IValidator<GeneroCreateDto> createValidator,
            IValidator<GeneroUpdateDto> updateValidator)
        {
            _generoRepository = generoRepository;
            _mapper = mapper;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        /// <summary>
        /// Obtém todos os gêneros ativos
        /// </summary>
        /// <returns>Lista de gêneros</returns>
        [HttpGet]
        [ProducesResponseType(typeof(ResponseViewModel<IEnumerable<GeneroResponseDto>>), 200)]
        [ProducesResponseType(typeof(ResponseViewModel), 500)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var generos = await _generoRepository.GetAtivosAsync();
                var response = _mapper.Map<IEnumerable<GeneroResponseDto>>(generos);
                return Ok(ResponseViewModel<IEnumerable<GeneroResponseDto>>.SucessoResponse(response, "Gêneros obtidos com sucesso"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseViewModel.ErroResponse("Erro ao buscar gêneros", ex.Message));
            }
        }

        /// <summary>
        /// Obtém um gênero por ID
        /// </summary>
        /// <param name="id">ID do gênero</param>
        /// <returns>Gênero encontrado</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ResponseViewModel<GeneroResponseDto>), 200)]
        [ProducesResponseType(typeof(ResponseViewModel), 404)]
        [ProducesResponseType(typeof(ResponseViewModel), 500)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var genero = await _generoRepository.GetByIdAsync(id);
                if (genero == null || !genero.Ativo)
                {
                    return NotFound(ResponseViewModel.ErroResponse("Gênero não encontrado", $"Gênero com ID {id} não foi encontrado"));
                }

                var response = _mapper.Map<GeneroResponseDto>(genero);
                return Ok(ResponseViewModel<GeneroResponseDto>.SucessoResponse(response, "Gênero obtido com sucesso"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseViewModel.ErroResponse("Erro ao buscar gênero", ex.Message));
            }
        }

        /// <summary>
        /// Cria um novo gênero
        /// </summary>
        /// <param name="dto">Dados do gênero</param>
        /// <returns>Gênero criado</returns>
        [HttpPost]
        [ProducesResponseType(typeof(ResponseViewModel<GeneroResponseDto>), 201)]
        [ProducesResponseType(typeof(ResponseViewModel), 400)]
        [ProducesResponseType(typeof(ResponseViewModel), 409)]
        [ProducesResponseType(typeof(ResponseViewModel), 500)]
        public async Task<IActionResult> Create([FromBody] GeneroCreateDto dto)
        {
            try
            {
                var validationResult = await _createValidator.ValidateAsync(dto);
                if (!validationResult.IsValid)
                {
                    var erros = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    return BadRequest(ResponseViewModel.ErroResponse("Erro de validação", erros));
                }

                // Verifica se já existe gênero com o mesmo nome
                var generoExistente = await _generoRepository.GetByNomeAsync(dto.Nome);
                if (generoExistente != null)
                {
                    return Conflict(ResponseViewModel.ErroResponse("Gênero já existe", "Já existe um gênero com este nome"));
                }

                var genero = _mapper.Map<Genero>(dto);
                var generoCriado = await _generoRepository.AddAsync(genero);
                var response = _mapper.Map<GeneroResponseDto>(generoCriado);

                return CreatedAtAction(nameof(GetById), new { id = generoCriado.Id }, 
                    ResponseViewModel<GeneroResponseDto>.SucessoResponse(response, "Gênero criado com sucesso"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseViewModel.ErroResponse("Erro ao criar gênero", ex.Message));
            }
        }

        /// <summary>
        /// Atualiza um gênero existente
        /// </summary>
        /// <param name="id">ID do gênero</param>
        /// <param name="dto">Dados atualizados</param>
        /// <returns>Gênero atualizado</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ResponseViewModel<GeneroResponseDto>), 200)]
        [ProducesResponseType(typeof(ResponseViewModel), 400)]
        [ProducesResponseType(typeof(ResponseViewModel), 404)]
        [ProducesResponseType(typeof(ResponseViewModel), 409)]
        [ProducesResponseType(typeof(ResponseViewModel), 500)]
        public async Task<IActionResult> Update(int id, [FromBody] GeneroUpdateDto dto)
        {
            try
            {
                var validationResult = await _updateValidator.ValidateAsync(dto);
                if (!validationResult.IsValid)
                {
                    var erros = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    return BadRequest(ResponseViewModel.ErroResponse("Erro de validação", erros));
                }

                var genero = await _generoRepository.GetByIdAsync(id);
                if (genero == null || !genero.Ativo)
                {
                    return NotFound(ResponseViewModel.ErroResponse("Gênero não encontrado", $"Gênero com ID {id} não foi encontrado"));
                }

                // Verifica se já existe outro gênero com o mesmo nome
                var nomeExistente = await _generoRepository.NomeExistsAsync(dto.Nome, id);
                if (nomeExistente)
                {
                    return Conflict(ResponseViewModel.ErroResponse("Nome já existe", "Já existe outro gênero com este nome"));
                }

                genero.Atualizar(dto.Nome, dto.Descricao);
                await _generoRepository.UpdateAsync(genero);

                var response = _mapper.Map<GeneroResponseDto>(genero);
                return Ok(ResponseViewModel<GeneroResponseDto>.SucessoResponse(response, "Gênero atualizado com sucesso"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseViewModel.ErroResponse("Erro ao atualizar gênero", ex.Message));
            }
        }

        /// <summary>
        /// Remove um gênero (soft delete)
        /// </summary>
        /// <param name="id">ID do gênero</param>
        /// <returns>Confirmação da remoção</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ResponseViewModel), 200)]
        [ProducesResponseType(typeof(ResponseViewModel), 404)]
        [ProducesResponseType(typeof(ResponseViewModel), 500)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var genero = await _generoRepository.GetByIdAsync(id);
                if (genero == null || !genero.Ativo)
                {
                    return NotFound(ResponseViewModel.ErroResponse("Gênero não encontrado", $"Gênero com ID {id} não foi encontrado"));
                }

                genero.Inativar();
                await _generoRepository.UpdateAsync(genero);

                return Ok(ResponseViewModel.SucessoResponse("Gênero removido com sucesso"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseViewModel.ErroResponse("Erro ao remover gênero", ex.Message));
            }
        }
    }
}