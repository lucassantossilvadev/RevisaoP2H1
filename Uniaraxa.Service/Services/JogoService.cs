using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Service.Exceptions;

namespace Uniaraxa.Service.Services
{
    public class JogoService : IJogoService
    {
        private readonly IJogoRepository _jogoRepository;

        public JogoService(IJogoRepository jogoRepository)
        {
            _jogoRepository = jogoRepository;
        }

        public Jogo AddJogo(Jogo jogo)
        {
            jogo.Titulo = jogo.Titulo.Trim();

            if (_jogoRepository.ExisteTitulo(jogo.Titulo, 0))
            {
                throw new RegraDeNegocioException($"Já existe um jogo cadastrado com o título '{jogo.Titulo}'.");
            }

            _jogoRepository.AddJogo(jogo);
            return jogo;
        }

        public bool UpdateJogo(Jogo jogo)
        {
            var existente = _jogoRepository.GetJogoById(jogo.Id);
            if (existente is null)
            {
                return false;
            }

            jogo.Titulo = jogo.Titulo.Trim();

            if (_jogoRepository.ExisteTitulo(jogo.Titulo, jogo.Id))
            {
                throw new RegraDeNegocioException($"Já existe um jogo cadastrado com o título '{jogo.Titulo}'.");
            }

            _jogoRepository.UpdateJogo(jogo);
            return true;
        }

        public bool DeleteJogo(int id)
        {
            var existente = _jogoRepository.GetJogoById(id);
            if (existente is null)
            {
                return false;
            }

            _jogoRepository.DeleteJogo(id);
            return true;
        }

        public Jogo? GetJogoById(int id)
        {
            return _jogoRepository.GetJogoById(id);
        }

        public List<Jogo> GetAllJogos()
        {
            return _jogoRepository.GetAllJogos();
        }

        public List<Jogo> GetJogosByGenero(string genero)
        {
            return _jogoRepository.GetJogosByGenero(genero);
        }

        public List<Jogo> GetJogosAtivos()
        {
            return _jogoRepository.GetJogosAtivos();
        }
    }
}
