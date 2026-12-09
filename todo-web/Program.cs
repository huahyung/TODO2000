using MySql.Data.MySqlClient;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

string connection = "Server=localhost;Database=todo;Uid=root;Pwd=vika_17092007;";

// Храним токены пользователей
Dictionary<string, int> tokens = new();

// Главная страница
app.MapGet("/", () => Results.Content("""
<!DOCTYPE html>
<html>
<head>
    <meta charset="UTF-8">
    <title>Мои заметки</title>
</head>
<body>
    <h2>Вход</h2>

    <input id="name" placeholder="Логин">
    <input id="pass" type="password" placeholder="Пароль">
    <button onclick="login()">Войти</button>

    <p id="message"></p>
    <div id="notes"></div>
    <div id="buttons"></div>

<script>
async function login() {
    let response = await fetch('/login', {
        method: 'POST',
        headers: {'Content-Type': 'application/json'},
        body: JSON.stringify({
            nickname: document.getElementById('name').value,
            password: document.getElementById('pass').value
        })
    });

    if (!response.ok) {
        document.getElementById('message').textContent = 'Ошибка входа';
        return;
    }

    let data = await response.json();

    sessionStorage.setItem('token', data.token);

    loadNotes();
}

async function loadNotes() {
    let response = await fetch('/notes', {
        headers: {
            'Authorization': 'Bearer ' + sessionStorage.getItem('token')
        }
    });

    if (!response.ok) {
        message.textContent = 'Ошибка авторизации';
        return;
    }

    let notes = await response.json();
    let block = document.getElementById('notes');

    block.innerHTML = '<h2>Мои заметки</h2>';

    notes.forEach(note => {
        let div = document.createElement('div');
        let title = document.createElement('p');
        title.textContent = note.title;

        let date = document.createElement('p');
        date.textContent = note.date;

        let check = document.createElement('input');
        check.type = 'checkbox';
        check.checked = note.iscompleted == 1;
        

        div.append(title, date, check);
        block.append(div);
    });
}


if (sessionStorage.getItem('token')) loadNotes();
</script>
</body>
</html>
""", "text/html"));

// Вход
app.MapPost("/login", (LoginRequest user) =>
{
    using var con = new MySqlConnection(connection);
    con.Open();

    string sql = "SELECT idUsers FROM users WHERE Nickname=@name AND Password=@pass";

    using var cmd = new MySqlCommand(sql, con);
    cmd.Parameters.AddWithValue("@name", user.Nickname);
    cmd.Parameters.AddWithValue("@pass", user.Password);

    var result = cmd.ExecuteScalar();

    if (result == null)
        return Results.Unauthorized();

    int id = Convert.ToInt32(result);

    string token = Guid.NewGuid().ToString();

    tokens[token] = id;

    return Results.Ok(new { token });
});

app.MapGet("/notes", (HttpContext context) =>
{
    string token = context.Request.Headers.Authorization
        .ToString().Replace("Bearer ", "");

    if (!tokens.ContainsKey(token))
        return Results.Unauthorized();

    int id = tokens[token];

    using var con = new MySqlConnection(connection);
    con.Open();

    string sql = """
        SELECT title, iscompleted, timecreated
        FROM todoitems
        WHERE idUsers = @id
        """;

    using var cmd = new MySqlCommand(sql, con);
    cmd.Parameters.AddWithValue("@id", id);

    using var reader = cmd.ExecuteReader();

    var notes = new List<object>();

    while (reader.Read())
    {
        notes.Add(new
        {
            title = reader["title"].ToString(),
            iscompleted = Convert.ToInt32(reader["iscompleted"]),
            date = Convert.ToDateTime(reader["timecreated"]).ToString("dd.MM.yyyy")
        });
    }

    return Results.Ok(notes);
});


app.Run();

record LoginRequest(string Nickname, string Password);
