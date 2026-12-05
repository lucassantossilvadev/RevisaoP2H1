using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Service.Services
{
    public interface IJogoService
    {
        public Jogo AddJogo(Jogo jogo);
        public bool UpdateJogo(Jogo jogo);
        public bool DeleteJogo(int id);
        public Jogo? GetJogoById(int id);
        public List<Jogo> GetAllJogos();
        public List<Jogo> GetJogosByGenero(string genero);
        public List<Jogo> GetJogosAtivos();
    }
}
