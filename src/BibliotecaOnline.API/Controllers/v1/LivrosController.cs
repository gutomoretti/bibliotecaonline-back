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
    /// Controller para gerenciamento de livros
    /// </summary>
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public class LivrosController : ControllerBase
    {
        private readonly ILivroRepository _livroRepository;
        private readonly IAutorRepository _autorRepository;
        private readonly IGeneroRepository _generoRepository;
        private readonly IMapper _mapper;
        private readonly IValidator<LivroCreateDto> _createValidator;
        private readonly IValidator<LivroUpdateDto> _updateValidator;

        public LivrosController(
            ILivroRepository livroRepository,
            IAutorRepository autorRepository,
            IGeneroRepository generoRepository,
            IMapper mapper,
            IValidator<LivroCreateDto> createValidator,
            IValidator<LivroUpdateDto> updateValidator)
        {
            _livroRepository = livroRepository;
            _autorRepository = autorRepository;
            _generoRepository = generoRepository;
            _mapper = mapper;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        /// <summary>
        /// Obtém todos os livros ativos
        /// </summary>
        /// <returns>Lista de livros</returns>
        [HttpGet]
        [ProducesResponseType(typeof(ResponseViewModel<IEnumerable<LivroResponseDto>>), 200)]
        [ProducesResponseType(typeof(ResponseViewModel), 500)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var livros = await _livroRepository.GetAtivosAsync();
                var response = _mapper.Map<IEnumerable<LivroResponseDto>>(livros);
                return Ok(ResponseViewModel<IEnumerable<LivroResponseDto>>.SucessoResponse(response, "Livros obtidos com sucesso"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseViewModel.ErroResponse("Erro ao buscar livros", ex.Message));
            }
        }

        /// <summary>
        /// Obtém um livro por ID
        /// </summary>
        /// <param name="id">ID do livro</param>
        /// <returns>Livro encontrado</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ResponseViewModel<LivroResponseDto>), 200)]
        [ProducesResponseType(typeof(ResponseViewModel), 404)]
        [ProducesResponseType(typeof(ResponseViewModel), 500)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var livro = await _livroRepository.GetByIdAsync(id);
                if (livro == null || !livro.Ativo)
                {
                    return NotFound(ResponseViewModel.ErroResponse("Livro não encontrado", $"Livro com ID {id} não foi encontrado"));
                }

                var response = _mapper.Map<LivroResponseDto>(livro);
                return Ok(ResponseViewModel<LivroResponseDto>.SucessoResponse(response, "Livro obtido com sucesso"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseViewModel.ErroResponse("Erro ao buscar livro", ex.Message));
            }
        }

        /// <summary>
        /// Busca livros por título
        /// </summary>
        /// <param name="titulo">Título do livro</param>
        /// <returns>Lista de livros encontrados</returns>
        [HttpGet("buscar/titulo/{titulo}")]
        [ProducesResponseType(typeof(ResponseViewModel<IEnumerable<LivroResponseDto>>), 200)]
        [ProducesResponseType(typeof(ResponseViewModel), 500)]
        public async Task<IActionResult> GetByTitulo(string titulo)
        {
            try
            {
                var livros = await _livroRepository.GetByTituloAsync(titulo);
                var response = _mapper.Map<IEnumerable<LivroResponseDto>>(livros);
                return Ok(ResponseViewModel<IEnumerable<LivroResponseDto>>.SucessoResponse(response, "Livros encontrados com sucesso"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseViewModel.ErroResponse("Erro ao buscar livros", ex.Message));
            }
        }

        /// <summary>
        /// Busca livros por autor
        /// </summary>
        /// <param name="autorId">ID do autor</param>
        /// <returns>Lista de livros do autor</returns>
        [HttpGet("autor/{autorId}")]
        [ProducesResponseType(typeof(ResponseViewModel<IEnumerable<LivroResponseDto>>), 200)]
        [ProducesResponseType(typeof(ResponseViewModel), 500)]
        public async Task<IActionResult> GetByAutor(int autorId)
        {
            try
            {
                var livros = await _livroRepository.GetByAutorAsync(autorId);
                var response = _mapper.Map<IEnumerable<LivroResponseDto>>(livros);
                return Ok(ResponseViewModel<IEnumerable<LivroResponseDto>>.SucessoResponse(response, "Livros do autor encontrados com sucesso"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseViewModel.ErroResponse("Erro ao buscar livros", ex.Message));
            }
        }

        /// <summary>
        /// Busca livros por gênero
        /// </summary>
        /// <param name="generoId">ID do gênero</param>
        /// <returns>Lista de livros do gênero</returns>
        [HttpGet("genero/{generoId}")]
        [ProducesResponseType(typeof(ResponseViewModel<IEnumerable<LivroResponseDto>>), 200)]
        [ProducesResponseType(typeof(ResponseViewModel), 500)]
        public async Task<IActionResult> GetByGenero(int generoId)
        {
            try
            {
                var livros = await _livroRepository.GetByGeneroAsync(generoId);
                var response = _mapper.Map<IEnumerable<LivroResponseDto>>(livros);
                return Ok(ResponseViewModel<IEnumerable<LivroResponseDto>>.SucessoResponse(response, "Livros do gênero encontrados com sucesso"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseViewModel.ErroResponse("Erro ao buscar livros", ex.Message));
            }
        }

        /// <summary>
        /// Busca livros por ano de publicação
        /// </summary>
        /// <param name="ano">Ano de publicação</param>
        /// <returns>Lista de livros do ano</returns>
        [HttpGet("ano/{ano}")]
        [ProducesResponseType(typeof(ResponseViewModel<IEnumerable<LivroResponseDto>>), 200)]
        [ProducesResponseType(typeof(ResponseViewModel), 500)]
        public async Task<IActionResult> GetByAno(int ano)
        {
            try
            {
                var livros = await _livroRepository.GetByAnoPublicacaoAsync(ano);
                var response = _mapper.Map<IEnumerable<LivroResponseDto>>(livros);
                return Ok(ResponseViewModel<IEnumerable<LivroResponseDto>>.SucessoResponse(response, "Livros do ano encontrados com sucesso"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseViewModel.ErroResponse("Erro ao buscar livros", ex.Message));
            }
        }

        /// <summary>
        /// Cria um novo livro
        /// </summary>
        /// <param name="dto">Dados do livro</param>
        /// <returns>Livro criado</returns>
        [HttpPost]
        [ProducesResponseType(typeof(ResponseViewModel<LivroResponseDto>), 201)]
        [ProducesResponseType(typeof(ResponseViewModel), 400)]
        [ProducesResponseType(typeof(ResponseViewModel), 404)]
        [ProducesResponseType(typeof(ResponseViewModel), 409)]
        [ProducesResponseType(typeof(ResponseViewModel), 500)]
        public async Task<IActionResult> Create([FromBody] LivroCreateDto dto)
        {
            try
            {
                var validationResult = await _createValidator.ValidateAsync(dto);
                if (!validationResult.IsValid)
                {
                    var erros = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    return BadRequest(ResponseViewModel.ErroResponse("Erro de validação", erros));
                }

                // Verifica se o autor existe
                var autor = await _autorRepository.GetByIdAsync(dto.AutorId);
                if (autor == null || !autor.Ativo)
                {
                    return NotFound(ResponseViewModel.ErroResponse("Autor não encontrado", $"Autor com ID {dto.AutorId} não foi encontrado"));
                }

                // Verifica se o gênero existe
                var genero = await _generoRepository.GetByIdAsync(dto.GeneroId);
                if (genero == null || !genero.Ativo)
                {
                    return NotFound(ResponseViewModel.ErroResponse("Gênero não encontrado", $"Gênero com ID {dto.GeneroId} não foi encontrado"));
                }

                // Verifica se já existe livro com o mesmo ISBN
                if (!string.IsNullOrEmpty(dto.ISBN))
                {
                    var isbnExistente = await _livroRepository.ISBNExistsAsync(dto.ISBN);
                    if (isbnExistente)
                    {
                        return Conflict(ResponseViewModel.ErroResponse("ISBN já existe", "Já existe um livro com este ISBN"));
                    }
                }

                var livro = _mapper.Map<Livro>(dto);
                var livroCriado = await _livroRepository.AddAsync(livro);
                var response = _mapper.Map<LivroResponseDto>(livroCriado);

                return CreatedAtAction(nameof(GetById), new { id = livroCriado.Id }, 
                    ResponseViewModel<LivroResponseDto>.SucessoResponse(response, "Livro criado com sucesso"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseViewModel.ErroResponse("Erro ao criar livro", ex.Message));
            }
        }

        /// <summary>
        /// Atualiza um livro existente
        /// </summary>
        /// <param name="id">ID do livro</param>
        /// <param name="dto">Dados atualizados</param>
        /// <returns>Livro atualizado</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ResponseViewModel<LivroResponseDto>), 200)]
        [ProducesResponseType(typeof(ResponseViewModel), 400)]
        [ProducesResponseType(typeof(ResponseViewModel), 404)]
        [ProducesResponseType(typeof(ResponseViewModel), 409)]
        [ProducesResponseType(typeof(ResponseViewModel), 500)]
        public async Task<IActionResult> Update(int id, [FromBody] LivroUpdateDto dto)
        {
            try
            {
                var validationResult = await _updateValidator.ValidateAsync(dto);
                if (!validationResult.IsValid)
                {
                    var erros = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    return BadRequest(ResponseViewModel.ErroResponse("Erro de validação", erros));
                }

                var livro = await _livroRepository.GetByIdAsync(id);
                if (livro == null || !livro.Ativo)
                {
                    return NotFound(ResponseViewModel.ErroResponse("Livro não encontrado", $"Livro com ID {id} não foi encontrado"));
                }

                // Verifica se o autor existe
                var autor = await _autorRepository.GetByIdAsync(dto.AutorId);
                if (autor == null || !autor.Ativo)
                {
                    return NotFound(ResponseViewModel.ErroResponse("Autor não encontrado", $"Autor com ID {dto.AutorId} não foi encontrado"));
                }

                // Verifica se o gênero existe
                var genero = await _generoRepository.GetByIdAsync(dto.GeneroId);
                if (genero == null || !genero.Ativo)
                {
                    return NotFound(ResponseViewModel.ErroResponse("Gênero não encontrado", $"Gênero com ID {dto.GeneroId} não foi encontrado"));
                }

                // Verifica se já existe outro livro com o mesmo ISBN
                if (!string.IsNullOrEmpty(dto.ISBN))
                {
                    var isbnExistente = await _livroRepository.ISBNExistsAsync(dto.ISBN, id);
                    if (isbnExistente)
                    {
                        return Conflict(ResponseViewModel.ErroResponse("ISBN já existe", "Já existe outro livro com este ISBN"));
                    }
                }

                livro.Atualizar(dto.Titulo, dto.AnoPublicacao, dto.AutorId, dto.GeneroId, 
                               dto.Subtitulo, dto.ISBN, dto.NumeroPaginas, dto.Editora, 
                               dto.Sinopse, dto.Idioma);
                await _livroRepository.UpdateAsync(livro);

                var response = _mapper.Map<LivroResponseDto>(livro);
                return Ok(ResponseViewModel<LivroResponseDto>.SucessoResponse(response, "Livro atualizado com sucesso"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseViewModel.ErroResponse("Erro ao atualizar livro", ex.Message));
            }
        }

        /// <summary>
        /// Remove um livro (soft delete)
        /// </summary>
        /// <param name="id">ID do livro</param>
        /// <returns>Confirmação da remoção</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ResponseViewModel), 200)]
        [ProducesResponseType(typeof(ResponseViewModel), 404)]
        [ProducesResponseType(typeof(ResponseViewModel), 500)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var livro = await _livroRepository.GetByIdAsync(id);
                if (livro == null || !livro.Ativo)
                {
                    return NotFound(ResponseViewModel.ErroResponse("Livro não encontrado", $"Livro com ID {id} não foi encontrado"));
                }

                livro.Inativar();
                await _livroRepository.UpdateAsync(livro);

                return Ok(ResponseViewModel.SucessoResponse("Livro removido com sucesso"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseViewModel.ErroResponse("Erro ao remover livro", ex.Message));
            }
        }
    }
}