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
    /// Controller para gerenciamento de autores
    /// </summary>
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public class AutoresController : ControllerBase
    {
        private readonly IAutorRepository _autorRepository;
        private readonly IMapper _mapper;
        private readonly IValidator<AutorCreateDto> _createValidator;
        private readonly IValidator<AutorUpdateDto> _updateValidator;

        public AutoresController(
            IAutorRepository autorRepository,
            IMapper mapper,
            IValidator<AutorCreateDto> createValidator,
            IValidator<AutorUpdateDto> updateValidator)
        {
            _autorRepository = autorRepository;
            _mapper = mapper;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        /// <summary>
        /// Obtém todos os autores ativos
        /// </summary>
        /// <returns>Lista de autores</returns>
        [HttpGet]
        [ProducesResponseType(typeof(ResponseViewModel<IEnumerable<AutorResponseDto>>), 200)]
        [ProducesResponseType(typeof(ResponseViewModel), 500)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var autores = await _autorRepository.GetAtivosAsync();
                var response = _mapper.Map<IEnumerable<AutorResponseDto>>(autores);
                return Ok(ResponseViewModel<IEnumerable<AutorResponseDto>>.SucessoResponse(response, "Autores obtidos com sucesso"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseViewModel.ErroResponse("Erro ao buscar autores", ex.Message));
            }
        }

        /// <summary>
        /// Obtém um autor por ID
        /// </summary>
        /// <param name="id">ID do autor</param>
        /// <returns>Autor encontrado</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ResponseViewModel<AutorResponseDto>), 200)]
        [ProducesResponseType(typeof(ResponseViewModel), 404)]
        [ProducesResponseType(typeof(ResponseViewModel), 500)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var autor = await _autorRepository.GetByIdAsync(id);
                if (autor == null || !autor.Ativo)
                {
                    return NotFound(ResponseViewModel.ErroResponse("Autor não encontrado", $"Autor com ID {id} não foi encontrado"));
                }

                var response = _mapper.Map<AutorResponseDto>(autor);
                return Ok(ResponseViewModel<AutorResponseDto>.SucessoResponse(response, "Autor obtido com sucesso"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseViewModel.ErroResponse("Erro ao buscar autor", ex.Message));
            }
        }

        /// <summary>
        /// Busca autores por nome
        /// </summary>
        /// <param name="nome">Nome do autor</param>
        /// <returns>Lista de autores encontrados</returns>
        [HttpGet("buscar/{nome}")]
        [ProducesResponseType(typeof(ResponseViewModel<IEnumerable<AutorResponseDto>>), 200)]
        [ProducesResponseType(typeof(ResponseViewModel), 500)]
        public async Task<IActionResult> GetByNome(string nome)
        {
            try
            {
                var autores = await _autorRepository.GetByNomeAsync(nome);
                var response = _mapper.Map<IEnumerable<AutorResponseDto>>(autores);
                return Ok(ResponseViewModel<IEnumerable<AutorResponseDto>>.SucessoResponse(response, "Autores encontrados com sucesso"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseViewModel.ErroResponse("Erro ao buscar autores", ex.Message));
            }
        }

        /// <summary>
        /// Cria um novo autor
        /// </summary>
        /// <param name="dto">Dados do autor</param>
        /// <returns>Autor criado</returns>
        [HttpPost]
        [ProducesResponseType(typeof(ResponseViewModel<AutorResponseDto>), 201)]
        [ProducesResponseType(typeof(ResponseViewModel), 400)]
        [ProducesResponseType(typeof(ResponseViewModel), 409)]
        [ProducesResponseType(typeof(ResponseViewModel), 500)]
        public async Task<IActionResult> Create([FromBody] AutorCreateDto dto)
        {
            try
            {
                var validationResult = await _createValidator.ValidateAsync(dto);
                if (!validationResult.IsValid)
                {
                    var erros = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    return BadRequest(ResponseViewModel.ErroResponse("Erro de validação", erros));
                }

                // Verifica se já existe autor com o mesmo nome
                var autorExistente = await _autorRepository.NomeExistsAsync(dto.Nome);
                if (autorExistente)
                {
                    return Conflict(ResponseViewModel.ErroResponse("Autor já existe", "Já existe um autor com este nome"));
                }

                var autor = _mapper.Map<Autor>(dto);
                var autorCriado = await _autorRepository.AddAsync(autor);
                var response = _mapper.Map<AutorResponseDto>(autorCriado);

                return CreatedAtAction(nameof(GetById), new { id = autorCriado.Id }, 
                    ResponseViewModel<AutorResponseDto>.SucessoResponse(response, "Autor criado com sucesso"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseViewModel.ErroResponse("Erro ao criar autor", ex.Message));
            }
        }

        /// <summary>
        /// Atualiza um autor existente
        /// </summary>
        /// <param name="id">ID do autor</param>
        /// <param name="dto">Dados atualizados</param>
        /// <returns>Autor atualizado</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ResponseViewModel<AutorResponseDto>), 200)]
        [ProducesResponseType(typeof(ResponseViewModel), 400)]
        [ProducesResponseType(typeof(ResponseViewModel), 404)]
        [ProducesResponseType(typeof(ResponseViewModel), 409)]
        [ProducesResponseType(typeof(ResponseViewModel), 500)]
        public async Task<IActionResult> Update(int id, [FromBody] AutorUpdateDto dto)
        {
            try
            {
                var validationResult = await _updateValidator.ValidateAsync(dto);
                if (!validationResult.IsValid)
                {
                    var erros = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    return BadRequest(ResponseViewModel.ErroResponse("Erro de validação", erros));
                }

                var autor = await _autorRepository.GetByIdAsync(id);
                if (autor == null || !autor.Ativo)
                {
                    return NotFound(ResponseViewModel.ErroResponse("Autor não encontrado", $"Autor com ID {id} não foi encontrado"));
                }

                // Verifica se já existe outro autor com o mesmo nome
                var nomeExistente = await _autorRepository.NomeExistsAsync(dto.Nome, id);
                if (nomeExistente)
                {
                    return Conflict(ResponseViewModel.ErroResponse("Nome já existe", "Já existe outro autor com este nome"));
                }

                autor.Atualizar(dto.Nome, dto.Biografia, dto.DataNascimento, dto.Nacionalidade);
                await _autorRepository.UpdateAsync(autor);

                var response = _mapper.Map<AutorResponseDto>(autor);
                return Ok(ResponseViewModel<AutorResponseDto>.SucessoResponse(response, "Autor atualizado com sucesso"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseViewModel.ErroResponse("Erro ao atualizar autor", ex.Message));
            }
        }

        /// <summary>
        /// Remove um autor (soft delete)
        /// </summary>
        /// <param name="id">ID do autor</param>
        /// <returns>Confirmação da remoção</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ResponseViewModel), 200)]
        [ProducesResponseType(typeof(ResponseViewModel), 404)]
        [ProducesResponseType(typeof(ResponseViewModel), 500)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var autor = await _autorRepository.GetByIdAsync(id);
                if (autor == null || !autor.Ativo)
                {
                    return NotFound(ResponseViewModel.ErroResponse("Autor não encontrado", $"Autor com ID {id} não foi encontrado"));
                }

                autor.Inativar();
                await _autorRepository.UpdateAsync(autor);

                return Ok(ResponseViewModel.SucessoResponse("Autor removido com sucesso"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseViewModel.ErroResponse("Erro ao remover autor", ex.Message));
            }
        }
    }
}