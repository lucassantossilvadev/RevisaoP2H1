using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Context;

namespace Uniaraxa.Infra.Repositories
{
    public class JogoRepository : IJogoRepository
    {
        private readonly DbContext _context;

        public JogoRepository(DbContext context)
        {
            _context = context;
        }

        public void AddJogo(Jogo jogo)
        {
            const string sql = @"
            INSERT INTO Jogo (Titulo, Genero, AnoLancamento, Desenvolvedora, Preco, Ativo)
            VALUES (@Titulo, @Genero, @AnoLancamento, @Desenvolvedora, @Preco, @Ativo);
            SELECT last_insert_rowid();";

            using var connection = _context.CreateConnection();
            jogo.Id = connection.ExecuteScalar<int>(sql, jogo);
        }

        public void UpdateJogo(Jogo jogo)
        {
            const string sql = @"
            UPDATE Jogo
            SET Titulo = @Titulo,
                Genero = @Genero,
                AnoLancamento = @AnoLancamento,
                Desenvolvedora = @Desenvolvedora,
                Preco = @Preco,
                Ativo = @Ativo
            WHERE Id = @Id;";

            using var connection = _context.CreateConnection();
            connection.Execute(sql, jogo);
        }

        public void DeleteJogo(int id)
        {
            const string sql = "DELETE FROM Jogo WHERE Id = @Id;";

            using var connection = _context.CreateConnection();
            connection.Execute(sql, new { Id = id });
        }

        public Jogo? GetJogoById(int id)
        {
            const string sql = @"
            SELECT Id, Titulo, Genero, AnoLancamento, Desenvolvedora, Preco, Ativo
            FROM Jogo
            WHERE Id = @Id;";

            using var connection = _context.CreateConnection();
            return connection.QueryFirstOrDefault<Jogo>(sql, new { Id = id });
        }

        public List<Jogo> GetAllJogos()
        {
            const string sql = @"
            SELECT Id, Titulo, Genero, AnoLancamento, Desenvolvedora, Preco, Ativo
            FROM Jogo
            ORDER BY Id;";

            using var connection = _context.CreateConnection();
            return connection.Query<Jogo>(sql).ToList();
        }

        public List<Jogo> GetJogosByGenero(string genero)
        {
            const string sql = @"
            SELECT Id, Titulo, Genero, AnoLancamento, Desenvolvedora, Preco, Ativo
            FROM Jogo
            WHERE Genero = @Genero COLLATE NOCASE
            ORDER BY Id;";

            using var connection = _context.CreateConnection();
            return connection.Query<Jogo>(sql, new { Genero = genero }).ToList();
        }

        public List<Jogo> GetJogosAtivos()
        {
            const string sql = @"
            SELECT Id, Titulo, Genero, AnoLancamento, Desenvolvedora, Preco, Ativo
            FROM Jogo
            WHERE Ativo = 1
            ORDER BY Id;";

            using var connection = _context.CreateConnection();
            return connection.Query<Jogo>(sql).ToList();
        }

        public bool ExisteTitulo(string titulo, int ignorarId)
        {
            const string sql = @"
            SELECT COUNT(1)
            FROM Jogo
            WHERE Titulo = @Titulo COLLATE NOCASE
              AND Id <> @IgnorarId;";

            using var connection = _context.CreateConnection();
            return connection.ExecuteScalar<int>(sql, new { Titulo = titulo, IgnorarId = ignorarId }) > 0;
        }
    }
}
