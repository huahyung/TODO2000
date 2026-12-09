
using MySql.Data.MySqlClient;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

string connection = "Server=localhost;Database=todo;Uid=root;Pwd=vika_17092007;";


Dictionary<string, int> tokens = new();


int? GetUserId(HttpContext context)
{
    string token = context.Request.Headers.Authorization
        .ToString()
        .Replace("Bearer ", "");

    if (!tokens.ContainsKey(token))
        return null;

    return tokens[token];
}



app.MapGet("/", () => Results.Content("""
<!DOCTYPE html>
<html>
<head>
    <meta charset="UTF-8">
    <title>Мои заметки</title>

    <style>
        body {
            font-family: Arial, sans-serif;
            margin: 30px;
            background: #f4f4f4;
        }

        h2, h3 {
            color: #6495ED;
        }

        .note {
            background: #F5FFFA;
            padding: 15px;
            margin: 10px 0;
            border: 2px solid transparent;
            border-radius: 10px;
            cursor: pointer;
            transition: 0.2s;
        }

        .note:hover {
            background: #eeeeee;
        }

        .note.selected {
            border: 2px solid #4285f4;
            background: #e8f0fe;
        }

        button {
            padding: 9px 16px;
            margin: 5px;
            cursor: pointer;
            border: none;
            border-radius: 5px;
            background: #ADD8E6;
            color: white;
        }

        button:hover {
            background: #6495ED;
        }

        .delete {
            background: #e53935;
        }

        .delete:hover {
            background: #b71c1c;
        }

        input {
            padding: 10px;
            margin: 5px;
            border: 1px solid #ccc;
            border-radius: 5px;
        }

        .controls {
            background: white;
            padding: 15px;
            border-radius: 10px;
            margin-top: 20px;
        }

        .status {
            display: flex;
            align-items: center;
            gap: 8px;
        }

        .status input {
            cursor: pointer;
        }

        .status label {
            cursor: pointer;
        }
    </style>
</head>

<body>

    <h2>Вход</h2>

    <input id="name" placeholder="Логин">
    <input id="pass" type="password" placeholder="Пароль">

    <button onclick="login()">Войти</button>

    <p id="message"></p>

    <div id="notes"></div>


<script>

    let selectedNote = null;
    let selectedCompleted = 0;


    // АВТОРИЗАЦИЯ
    async function login() {

        let response = await fetch('/login', {

            method: 'POST',

            headers: {
                'Content-Type': 'application/json'
            },

            body: JSON.stringify({
                nickname: document.getElementById('name').value,
                password: document.getElementById('pass').value
            })

        });

        if (!response.ok) {

            document.getElementById('message').textContent =
                'Ошибка входа';

            return;
        }

        let data = await response.json();

        sessionStorage.setItem('token', data.token);

        document.getElementById('message').textContent = '';

        loadNotes();
    }


    // ЗАГРУЗКА ЗАМЕТОК
    async function loadNotes() {

        let response = await fetch('/notes', {

            headers: {
                'Authorization': 'Bearer ' +
                    sessionStorage.getItem('token')
            }

        });

        if (!response.ok) {

            document.getElementById('message').textContent =
                'Ошибка авторизации';

            return;
        }

        let notes = await response.json();

        let block = document.getElementById('notes');

        block.innerHTML = `

            <h2>Мои заметки</h2>

            <input
                id="newTitle"
                placeholder="Название новой заметки"
            >

            <button onclick="addNote()">
                Добавить заметку
            </button>

            <hr>

            <h3>Список заметок</h3>

            <div id="noteList"></div>

            <div class="controls">

                <h3>Управление заметкой</h3>

                <p>Выбери заметку нажатием мышки.</p>

                <input
                    id="editTitle"
                    placeholder="Новое название"
                >

                <br>

                <button onclick="updateNote()">
                    Изменить
                </button>

                <button class="delete" onclick="deleteNote()">
                    Удалить
                </button>

            </div>

        `;

        let list = document.getElementById('noteList');

        selectedNote = null;
        selectedCompleted = 0;

        document.getElementById('editTitle').value = '';


        // СОЗДАНИЕ КАРТОЧЕК
        notes.forEach(note => {

            let div = document.createElement('div');

            div.className = 'note';


            // Название
            let title = document.createElement('h3');

            title.textContent = note.title;


            // Дата
            let date = document.createElement('p');

            date.textContent = 'Дата создания: ' + note.date;


            // ЧЕКБОКС ВЫПОЛНЕНИЯ
            let statusDiv = document.createElement('div');

            statusDiv.className = 'status';

            let check = document.createElement('input');

            check.type = 'checkbox';

            check.checked = note.iscompleted == 1;


            let label = document.createElement('label');

            label.textContent = 'Выполнено';


            statusDiv.append(check, label);

            div.append(title, date, statusDiv);


            // ВЫБОР ЗАМЕТКИ МЫШКОЙ
            div.onclick = function() {

                document.querySelectorAll('.note').forEach(item => {

                    item.classList.remove('selected');

                });

                div.classList.add('selected');

                selectedNote = note.id;

                selectedCompleted = note.iscompleted;

                document.getElementById('editTitle').value =
                    note.title;

            };


            // ИЗМЕНЕНИЕ ЧЕКБОКСА
            check.onclick = function(event) {

                event.stopPropagation();

            };


            check.onchange = async function() {

                let newStatus = check.checked ? 1 : 0;

                let response = await fetch('/notes/' + note.id, {

                    method: 'PUT',

                    headers: {
                        'Content-Type': 'application/json',

                        'Authorization': 'Bearer ' +
                            sessionStorage.getItem('token')
                    },

                    body: JSON.stringify({

                        title: note.title,

                        iscompleted: newStatus

                    })

                });


                if (response.ok) {

                    note.iscompleted = newStatus;

                    if (selectedNote === note.id) {

                        selectedCompleted = newStatus;

                    }

                    label.textContent = 'Выполнено';

                } else {

                    check.checked = !check.checked;

                    alert('Ошибка изменения статуса');

                }

            };


            list.append(div);

        });

    }


    // ДОБАВЛЕНИЕ ЗАМЕТКИ
    async function addNote() {

        let title = document.getElementById('newTitle').value;

        if (!title.trim()) {

            alert('Введите название заметки');

            return;
        }

        let response = await fetch('/notes', {

            method: 'POST',

            headers: {

                'Content-Type': 'application/json',

                'Authorization': 'Bearer ' +
                    sessionStorage.getItem('token')

            },

            body: JSON.stringify({

                title: title,

                iscompleted: 0

            })

        });


        if (response.ok) {

            loadNotes();

        } else {

            alert('Ошибка добавления заметки');

        }

    }


    // ИЗМЕНЕНИЕ ЗАМЕТКИ
    async function updateNote() {

        if (selectedNote === null) {

            alert('Сначала выберите заметку');

            return;
        }

        let title = document.getElementById('editTitle').value;

        if (!title.trim()) {

            alert('Введите новое название');

            return;
        }

        let response = await fetch('/notes/' + selectedNote, {

            method: 'PUT',

            headers: {

                'Content-Type': 'application/json',

                'Authorization': 'Bearer ' +
                    sessionStorage.getItem('token')

            },

            body: JSON.stringify({

                title: title,

                iscompleted: selectedCompleted

            })

        });


        if (response.ok) {

            loadNotes();

        } else {

            alert('Ошибка изменения заметки');

        }

    }


    // УДАЛЕНИЕ ЗАМЕТКИ
    async function deleteNote() {

        if (selectedNote === null) {

            alert('Сначала выберите заметку');

            return;
        }

        let answer = confirm(
            'Вы действительно хотите удалить эту заметку?'
        );

        if (!answer) return;


        let response = await fetch('/notes/' + selectedNote, {

            method: 'DELETE',

            headers: {

                'Authorization': 'Bearer ' +
                    sessionStorage.getItem('token')

            }

        });


        if (response.ok) {

            loadNotes();

        } else {

            alert('Ошибка удаления заметки');

        }

    }


    // АВТОМАТИЧЕСКАЯ ЗАГРУЗКА
    if (sessionStorage.getItem('token')) {

        loadNotes();

    }

</script>

</body>
</html>
""", "text/html"));



app.MapPost("/login", (LoginRequest user) =>
{
    using var con = new MySqlConnection(connection);

    con.Open();

    string sql = """
        SELECT idUsers
        FROM users
        WHERE Nickname = @name
        AND Password = @pass
        """;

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
    int? userId = GetUserId(context);

    if (userId == null)
        return Results.Unauthorized();

    using var con = new MySqlConnection(connection);

    con.Open();

    string sql = """
        SELECT idTodoItems, title, iscompleted, timecreated
        FROM todoitems
        WHERE idUsers = @id
        """;

    using var cmd = new MySqlCommand(sql, con);

    cmd.Parameters.AddWithValue("@id", userId);

    using var reader = cmd.ExecuteReader();

    var notes = new List<object>();

    while (reader.Read())
    {
        notes.Add(new
        {
            id = Convert.ToInt32(reader["idTodoItems"]),

            title = reader["title"].ToString(),

            iscompleted = Convert.ToInt32(reader["iscompleted"]),

            date = Convert.ToDateTime(reader["timecreated"])
                .ToString("dd.MM.yyyy")
        });
    }

    return Results.Ok(notes);
});


app.MapPost("/notes", (HttpContext context, NoteRequest note) =>
{
    int? userId = GetUserId(context);

    if (userId == null)
        return Results.Unauthorized();

    if (string.IsNullOrWhiteSpace(note.Title))
        return Results.BadRequest();

    using var con = new MySqlConnection(connection);

    con.Open();

    string sql = """
        INSERT INTO todoitems
        (title, iscompleted, timecreated, idUsers)
        VALUES
        (@title, 0, NOW(), @id)
        """;

    using var cmd = new MySqlCommand(sql, con);

    cmd.Parameters.AddWithValue("@title", note.Title);
    cmd.Parameters.AddWithValue("@id", userId);

    cmd.ExecuteNonQuery();

    return Results.Ok();
});



app.MapPut("/notes/{id}", (int id, HttpContext context, NoteRequest note) =>
{
    int? userId = GetUserId(context);

    if (userId == null)
        return Results.Unauthorized();

    if (string.IsNullOrWhiteSpace(note.Title))
        return Results.BadRequest();

    if (note.Iscompleted != 0 && note.Iscompleted != 1)
        return Results.BadRequest();

    using var con = new MySqlConnection(connection);

    con.Open();

    
    string checkSql = """
        SELECT COUNT(*)
        FROM todoitems
        WHERE idTodoItems = @id
        AND idUsers = @userId
        """;

    using var checkCmd = new MySqlCommand(checkSql, con);

    checkCmd.Parameters.AddWithValue("@id", id);
    checkCmd.Parameters.AddWithValue("@userId", userId);

    int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

    if (exists == 0)
        return Results.NotFound();

    string sql = """
        UPDATE todoitems
        SET title = @title,
            iscompleted = @completed
        WHERE idTodoItems = @id
        AND idUsers = @userId
        """;

    using var cmd = new MySqlCommand(sql, con);

    cmd.Parameters.AddWithValue("@title", note.Title);
    cmd.Parameters.AddWithValue("@completed", note.Iscompleted);
    cmd.Parameters.AddWithValue("@id", id);
    cmd.Parameters.AddWithValue("@userId", userId);

    cmd.ExecuteNonQuery();

    return Results.Ok();
});



app.MapDelete("/notes/{id}", (int id, HttpContext context) =>
{
    int? userId = GetUserId(context);

    if (userId == null)
        return Results.Unauthorized();

    using var con = new MySqlConnection(connection);

    con.Open();

    string sql = """
        DELETE FROM todoitems
        WHERE idTodoItems = @id
        AND idUsers = @userId
        """;

    using var cmd = new MySqlCommand(sql, con);

    cmd.Parameters.AddWithValue("@id", id);
    cmd.Parameters.AddWithValue("@userId", userId);

    int rows = cmd.ExecuteNonQuery();

    if (rows == 0)
        return Results.NotFound();

    return Results.Ok();
});


app.Run();
record LoginRequest(string Nickname, string Password);

record NoteRequest(string Title, int Iscompleted);
