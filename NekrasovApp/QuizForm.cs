namespace NekrasovApp;

public partial class QuizForm : Form
{
    private sealed record QuizQuestion(string Text, string[] Options, int CorrectIndex);

    private readonly QuizQuestion[] _questions =
    [
        new(
            "Какой файл задаёт фильтры исключения временных файлов из репозитория Git?",
            [".gitignore", ".gitmodules", ".gitkeep"],
            0),
        new(
            "Какая команда создаёт новую ветку и сразу переключается на неё?",
            ["git branch -d", "git checkout -b <имя>", "git merge --abort"],
            1),
        new(
            "Что настраивается в файле .gitattributes?",
            ["Логин и пароль GitHub", "Типы импортируемых файлов (text/binary) и EOL", "Список удалённых серверов"],
            1),
        new(
            "Какого типа системой контроля версий является Git?",
            ["Централизованной", "Распределённой", "Локальной без истории"],
            1),
        new(
            "Какая команда загружает копию чужого удалённого репозитория на компьютер?",
            ["git clone <URL>", "git init", "git status"],
            0)
    ];

    private int _currentIndex = 0;
    private int _score = 0;
    private bool _finished = false;

    public QuizForm(string? userName = null)
    {
        InitializeComponent();
        if (!string.IsNullOrWhiteSpace(userName))
        {
            lblQuizHeader.Text = $"Тест по Git — {userName}";
        }
        ShowQuestion();
    }

    private void ShowQuestion()
    {
        var q = _questions[_currentIndex];
        lblProgress.Text = $"Вопрос {_currentIndex + 1} из {_questions.Length} | Набрано баллов: {_score}";
        lblQuestion.Text = q.Text;
        rbOption1.Text = q.Options[0];
        rbOption2.Text = q.Options[1];
        rbOption3.Text = q.Options[2];
        rbOption1.Checked = false;
        rbOption2.Checked = false;
        rbOption3.Checked = false;
        btnNext.Text = _currentIndex == _questions.Length - 1 ? "Завершить тест" : "Ответить и далее";
    }

    private int GetSelectedOptionIndex()
    {
        if (rbOption1.Checked) return 0;
        if (rbOption2.Checked) return 1;
        if (rbOption3.Checked) return 2;
        return -1;
    }

    private void btnNext_Click(object? sender, EventArgs e)
    {
        if (_finished)
        {
            _currentIndex = 0;
            _score = 0;
            _finished = false;
            rbOption1.Enabled = rbOption2.Enabled = rbOption3.Enabled = true;
            lblResult.Text = string.Empty;
            ShowQuestion();
            return;
        }

        int selected = GetSelectedOptionIndex();
        if (selected == -1)
        {
            lblResult.ForeColor = Color.DarkRed;
            lblResult.Text = "Выберите один из вариантов ответа.";
            return;
        }

        if (selected == _questions[_currentIndex].CorrectIndex)
        {
            _score++;
            lblResult.ForeColor = Color.DarkGreen;
            lblResult.Text = "Верно!";
        }
        else
        {
            lblResult.ForeColor = Color.DarkRed;
            lblResult.Text = $"Неверно. Правильный ответ: {_questions[_currentIndex].Options[_questions[_currentIndex].CorrectIndex]}";
        }

        if (_currentIndex < _questions.Length - 1)
        {
            _currentIndex++;
            ShowQuestion();
        }
        else
        {
            _finished = true;
            rbOption1.Enabled = rbOption2.Enabled = rbOption3.Enabled = false;
            string grade = _score switch
            {
                5 => "5 (Отлично)",
                4 => "4 (Хорошо)",
                3 => "3 (Удовлетворительно)",
                _ => "2 (Необходимо повторить материал)"
            };
            lblProgress.Text = $"Тест завершён! Итог: {_score} из {_questions.Length}";
            lblResult.ForeColor = Color.DarkBlue;
            lblResult.Text = $"Результат: {_score}/{_questions.Length} — Оценка: {grade}";
            btnNext.Text = "Пройти заново";
        }
    }

    private void btnClose_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
