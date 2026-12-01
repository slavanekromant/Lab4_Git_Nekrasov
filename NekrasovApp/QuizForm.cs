namespace NekrasovApp
{
    /// <summary>
    /// Форма интерактивного тестирования по Git и GitHub (ветка feature/quiz-dolgopolov).
    /// </summary>
    public partial class QuizForm : Form
    {
        #region Вспомогательные типы

        /// <summary>
        /// Описывает один тестовый вопрос с вариантами ответов и индексом правильного ответа.
        /// </summary>
        private sealed record QuizQuestion(string Text, string[] Options, int CorrectIndex);

        #endregion

        #region Поля

        /// <summary>
        /// Набор контрольных вопросов по системам контроля версий Git и GitHub.
        /// </summary>
        private readonly QuizQuestion[] questions =
        [
            new QuizQuestion(
                "Какой файл задаёт фильтры исключения временных файлов из репозитория Git?",
                [".gitignore", ".gitmodules", ".gitkeep"],
                0),
            new QuizQuestion(
                "Какая команда создаёт новую ветку и сразу переключается на неё?",
                ["git branch -d", "git checkout -b <имя>", "git merge --abort"],
                1),
            new QuizQuestion(
                "Что настраивается в файле .gitattributes?",
                ["Логин и пароль GitHub", "Типы импортируемых файлов (text/binary) и EOL", "Список удалённых серверов"],
                1),
            new QuizQuestion(
                "Какого типа системой контроля версий является Git?",
                ["Централизованной", "Распределённой", "Локальной без истории"],
                1),
            new QuizQuestion(
                "Какая команда загружает копию чужого удалённого репозитория на компьютер?",
                ["git clone <URL>", "git init", "git status"],
                0)
        ];

        /// <summary>
        /// Индекс текущего отображаемого вопроса.
        /// </summary>
        private int currentIndex = 0;

        /// <summary>
        /// Количество правильных ответов, набранных пользователем.
        /// </summary>
        private int score = 0;

        /// <summary>
        /// Признак завершения прохождения теста.
        /// </summary>
        private bool isFinished = false;

        #endregion

        #region Конструктор

        /// <summary>
        /// Инициализирует новый экземпляр формы тестирования <see cref="QuizForm"/>.
        /// </summary>
        /// <param name="userName">Имя пользователя, проходящего тестирование.</param>
        public QuizForm(string userName = "")
        {
            InitializeComponent();
            if (!string.IsNullOrWhiteSpace(userName))
            {
                lblQuizHeader.Text = $"Тест по Git — {userName}";
            }

            ShowQuestion();
        }

        #endregion

        #region Вспомогательные методы

        /// <summary>
        /// Отображает текущий вопрос и сбрасывает выбранные переключатели ответов.
        /// </summary>
        private void ShowQuestion()
        {
            QuizQuestion currentQuestion = this.questions[this.currentIndex];
            lblProgress.Text = $"Вопрос {this.currentIndex + 1} из {this.questions.Length} | Набрано баллов: {this.score}";
            lblQuestion.Text = currentQuestion.Text;
            rbOption1.Text = currentQuestion.Options[0];
            rbOption2.Text = currentQuestion.Options[1];
            rbOption3.Text = currentQuestion.Options[2];
            rbOption1.Checked = false;
            rbOption2.Checked = false;
            rbOption3.Checked = false;

            if (this.currentIndex == this.questions.Length - 1)
            {
                btnNext.Text = "Завершить тест";
            }
            else
            {
                btnNext.Text = "Ответить и далее";
            }
        }

        /// <summary>
        /// Возвращает индекс выбранного варианта ответа либо -1, если вариант не выбран.
        /// </summary>
        /// <returns>Индекс ответа (0..2) или -1.</returns>
        private int GetSelectedOptionIndex()
        {
            if (rbOption1.Checked)
            {
                return 0;
            }

            if (rbOption2.Checked)
            {
                return 1;
            }

            if (rbOption3.Checked)
            {
                return 2;
            }

            return -1;
        }

        #endregion

        #region Обработчики событий

        /// <summary>
        /// Проверяет выбранный ответ и переходит к следующему вопросу или подводит итоги теста.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void btnNext_Click(object? sender, EventArgs e)
        {
            if (this.isFinished)
            {
                this.currentIndex = 0;
                this.score = 0;
                this.isFinished = false;
                rbOption1.Enabled = true;
                rbOption2.Enabled = true;
                rbOption3.Enabled = true;
                lblResult.Text = "";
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

            QuizQuestion currentQuestion = this.questions[this.currentIndex];
            if (selected == currentQuestion.CorrectIndex)
            {
                this.score++;
                lblResult.ForeColor = Color.DarkGreen;
                lblResult.Text = "Верно!";
            }
            else
            {
                lblResult.ForeColor = Color.DarkRed;
                lblResult.Text = $"Неверно. Правильный ответ: {currentQuestion.Options[currentQuestion.CorrectIndex]}";
            }

            if (this.currentIndex < this.questions.Length - 1)
            {
                this.currentIndex++;
                ShowQuestion();
            }
            else
            {
                this.isFinished = true;
                rbOption1.Enabled = false;
                rbOption2.Enabled = false;
                rbOption3.Enabled = false;

                string grade = this.score switch
                {
                    5 => "5 (Отлично)",
                    4 => "4 (Хорошо)",
                    3 => "3 (Удовлетворительно)",
                    _ => "2 (Необходимо повторить материал)"
                };

                lblProgress.Text = $"Тест завершён! Итог: {this.score} из {this.questions.Length}";
                lblResult.ForeColor = Color.DarkBlue;
                lblResult.Text = $"Результат: {this.score}/{this.questions.Length} — Оценка: {grade}";
                btnNext.Text = "Пройти заново";
            }
        }

        /// <summary>
        /// Закрывает окно тестирования.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void btnClose_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        #endregion
    }
}
