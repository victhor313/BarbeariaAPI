using System.Text.Json.Serialization;
using MySql.Data.MySqlClient; // 1. Garante a importação correta do MySQL

var builder = WebApplication.CreateBuilder(args);

// Libera o acesso para que o HTML 
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();
app.UseCors();

// A string de conexão vem da configuração (user-secrets, variável de ambiente
// ConnectionStrings__Barbearia ou appsettings local), nunca fixa no código.
string conexaoString = builder.Configuration.GetConnectionString("Barbearia")
    ?? throw new InvalidOperationException(
        "Connection string 'Barbearia' não configurada. Veja a seção 'Como executar' do README.");

app.MapGet("/", () => "Servidor da Barbearia funcionando! 🚀");

// ROTA DE CADASTRO CORRIGIDA
app.MapPost("/api/cadastrar", (Cliente novoCliente) =>
{
    using (MySqlConnection conn = new MySqlConnection(conexaoString))
    {
        try
        {
            conn.Open();

            string queryVerificacao = @"SELECT COUNT(*) FROM clientes 
                                      WHERE telefone = @telefone 
                                      OR email = @email
                                      OR (nome = @nome AND telefone = @telefone)";

            using (MySqlCommand cmdVerifica = new MySqlCommand(queryVerificacao, conn))
            {
                cmdVerifica.Parameters.AddWithValue("@nome", novoCliente.Nome);
                cmdVerifica.Parameters.AddWithValue("@telefone", novoCliente.Telefone);
                cmdVerifica.Parameters.AddWithValue("@email", novoCliente.Email);

                long clienteExiste = (long)cmdVerifica.ExecuteScalar();
                if (clienteExiste > 0)
                {
                    return Results.BadRequest(new { erro = "Regra de Negócio: Já existe um cliente cadastrado com este Nome, E-mail ou Telefone!" });
                }
            }

            // Grava apenas o hash BCrypt da senha (o salt já vai embutido no hash)
            string senhaHash = BCrypt.Net.BCrypt.HashPassword(novoCliente.Senha);

            string query = "INSERT INTO clientes (nome, telefone, email, senha_hash) VALUES (@nome, @telefone, @email, @senha_hash)";

            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@nome", novoCliente.Nome);
                cmd.Parameters.AddWithValue("@telefone", novoCliente.Telefone);
                cmd.Parameters.AddWithValue("@email", novoCliente.Email);
                cmd.Parameters.AddWithValue("@senha_hash", senhaHash);

                cmd.ExecuteNonQuery();
            }

            return Results.Ok(new { mensagem = $"Sucesso! {novoCliente.Nome} foi cadastrado." });
        }
        catch (Exception ex)
        {
            return Results.BadRequest(new { erro = "Erro no banco de dados: " + ex.Message });
        }
    }
});

// NOVA ROTA DE LOGIN SEGUINDO A MESMA ESTRUTURA
app.MapPost("/api/login", (LoginCliente dadosLogin) =>
{
    using (MySqlConnection conn = new MySqlConnection(conexaoString))
    {
        try
        {
            conn.Open();

            // Busca o cliente pelo e-mail ou telefone e compara a senha com o hash salvo
            string queryLogin = @"SELECT id_cliente, nome, telefone, email, senha_hash
                                  FROM clientes
                                  WHERE email = @usuario OR telefone = @usuario";

            using (MySqlCommand cmd = new MySqlCommand(queryLogin, conn))
            {
                cmd.Parameters.AddWithValue("@usuario", dadosLogin.Usuario);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read()
                        && !reader.IsDBNull(reader.GetOrdinal("senha_hash"))
                        && BCrypt.Net.BCrypt.Verify(dadosLogin.Senha, reader.GetString("senha_hash")))
                    {
                        return Results.Ok(new
                        {
                            Nome = reader.GetString("nome"),
                            Email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString("email"),
                            Mensagem = "Login efetuado com sucesso!"
                        });
                    }
                }
            }

            return Results.Json(new { erro = "Usuário (E-mail/Telefone) ou senha incorretos!" }, statusCode: 401);
        }
        catch (Exception ex)
        {
            return Results.BadRequest(new { erro = "Erro ao tentar realizar login: " + ex.Message });
        }
    }
});


// ==========================================
// ROTAS DE BARBEIROS
// ==========================================

// 1. ROTA DE LISTAGEM DE BARBEIROS (GET)
app.MapGet("/api/barbeiros", () =>
{
    var listaBarbeiros = new List<object>();

    using (MySqlConnection conn = new MySqlConnection(conexaoString))
    {
        try
        {
            conn.Open();
            string query = "SELECT id_barbeiro, nome, status, telefone, email, especialidade FROM barbeiros";

            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    listaBarbeiros.Add(new
                    {
                        id_barbeiro = reader.IsDBNull(0) ? null : (int?)reader.GetInt32(0),
                        nome = reader.IsDBNull(1) ? null : reader.GetString(1),
                        status = reader.IsDBNull(2) ? null : reader.GetString(2),
                        telefone = reader.IsDBNull(3) ? null : reader.GetString(3),
                        email = reader.IsDBNull(4) ? null : reader.GetString(4),
                        especialidade = reader.IsDBNull(5) ? null : reader.GetString(5)
                    });
                }
            }
            return Results.Ok(listaBarbeiros);
        }
        catch (Exception ex)
        {
            return Results.BadRequest(new { erro = "Erro ao buscar barbeiros: " + ex.Message });
        }
    }
});

// 2. ROTA DE CADASTRO DE BARBEIROS (POST)
app.MapPost("/api/barbeiros", (Barbeiros novoFuncionario) =>
{
    using (MySqlConnection conn = new MySqlConnection(conexaoString))
    {
        try
        {
            conn.Open();

            string query = "INSERT INTO barbeiros (nome, status, telefone, email, id_barbeiro, especialidade) " +
                           "VALUES (@nome, @status, @telefone, @email, @id_barbeiro, @especialidade)";

            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@nome", (object?)novoFuncionario.Nome ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@status", (object?)novoFuncionario.Status ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@telefone", (object?)novoFuncionario.Telefone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@email", (object?)novoFuncionario.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id_barbeiro", (object?)novoFuncionario.Id_barbeiro ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@especialidade", (object?)novoFuncionario.Especialidade ?? DBNull.Value);

                cmd.ExecuteNonQuery();
            }

            return Results.Ok(new { mensagem = $"Sucesso! O barbeiro {novoFuncionario.Nome} foi cadastrado." });
        }
        catch (Exception ex)
        {
            return Results.BadRequest(new { erro = "Erro no banco de dados: " + ex.Message });
        }
    }
});

// Inicializa o servidor na porta oficial do projeto
app.Run("http://localhost:5151");


// ==================================================================
// MODELOS E CLASSES
// ==================================================================

public record Cliente(string Nome, string Telefone, string Email, string Senha);
public record LoginCliente(string Usuario, string Senha);

public class Barbeiros
{
    [JsonPropertyName("nome")]
    public string? Nome { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("telefone")]
    public string? Telefone { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("id_barbeiro")]
    public int? Id_barbeiro { get; set; }

    [JsonPropertyName("especialidade")]
    public string? Especialidade { get; set; }
}
