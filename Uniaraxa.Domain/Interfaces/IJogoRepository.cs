using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces
{
    public interface IJogoRepository
    {
        public void AddJogo(Jogo jogo);
        public void UpdateJogo(Jogo jogo);
        public void DeleteJogo(int id);
        public Jogo? GetJogoById(int id);
        public List<Jogo> GetAllJogos();
        public List<Jogo> GetJogosByGenero(string genero);
        public List<Jogo> GetJogosAtivos();
        public bool ExisteTitulo(string titulo, int ignorarId);
    }
}
