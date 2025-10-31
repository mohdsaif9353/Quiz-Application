using Microsoft.AspNetCore.Mvc;
using Quiz_Application.Models;
using static Quiz_Application.Models.Question;

namespace Quiz_Application.Controllers
{

    public class HomeController : Controller
    {
        private List<Question> GetQuestions()
        {
            return new List<Question>
            {
                // General Knowledge Questions (5)
                new Question {
                    Id = 1,
                    Category = "General Knowledge",
                    QuestionText = "What is the capital of France?",
                    Options = new List<Option>
                    {
                        new Option { Id = 1, Text = "London" },
                        new Option { Id = 2, Text = "Berlin" },
                        new Option { Id = 3, Text = "Paris" },
                        new Option { Id = 4, Text = "Madrid" }
                    },
                    CorrectOptionId = 3
                },
                new Question {
                    Id = 2,
                    Category = "General Knowledge",
                    QuestionText = "Which planet is known as the Red Planet?",
                    Options = new List<Option>
                    {
                        new Option { Id = 1, Text = "Venus" },
                        new Option { Id = 2, Text = "Mars" },
                        new Option { Id = 3, Text = "Jupiter" },
                        new Option { Id = 4, Text = "Saturn" }
                    },
                    CorrectOptionId = 2
                },
                new Question {
                    Id = 3,
                    Category = "General Knowledge",
                    QuestionText = "What is the largest ocean on Earth?",
                    Options = new List<Option>
                    {
                        new Option { Id = 1, Text = "Atlantic Ocean" },
                        new Option { Id = 2, Text = "Indian Ocean" },
                        new Option { Id = 3, Text = "Arctic Ocean" },
                        new Option { Id = 4, Text = "Pacific Ocean" }
                    },
                    CorrectOptionId = 4
                },
                new Question {
                    Id = 4,
                    Category = "General Knowledge",
                    QuestionText = "Who wrote 'Romeo and Juliet'?",
                    Options = new List<Option>
                    {
                        new Option { Id = 1, Text = "Charles Dickens" },
                        new Option { Id = 2, Text = "William Shakespeare" },
                        new Option { Id = 3, Text = "Jane Austen" },
                        new Option { Id = 4, Text = "Mark Twain" }
                    },
                    CorrectOptionId = 2
                },
                new Question {
                    Id = 5,
                    Category = "General Knowledge",
                    QuestionText = "What is the chemical symbol for gold?",
                    Options = new List<Option>
                    {
                        new Option { Id = 1, Text = "Go" },
                        new Option { Id = 2, Text = "Gd" },
                        new Option { Id = 3, Text = "Au" },
                        new Option { Id = 4, Text = "Ag" }
                    },
                    CorrectOptionId = 3
                },

                // Islamic Studies Questions (3)
                new Question {
                    Id = 6,
                    Category = "Islamic Studies",
                    QuestionText = "How many pillars of Islam are there?",
                    Options = new List<Option>
                    {
                        new Option { Id = 1, Text = "4" },
                        new Option { Id = 2, Text = "5" },
                        new Option { Id = 3, Text = "6" },
                        new Option { Id = 4, Text = "7" }
                    },
                    CorrectOptionId = 2
                },
                new Question {
                    Id = 7,
                    Category = "Islamic Studies",
                    QuestionText = "Which is the first month of Islamic calendar?",
                    Options = new List<Option>
                    {
                        new Option { Id = 1, Text = "Rajab" },
                        new Option { Id = 2, Text = "Muharram" },
                        new Option { Id = 3, Text = "Ramadan" },
                        new Option { Id = 4, Text = "Shawwal" }
                    },
                    CorrectOptionId = 2
                },
                new Question {
                    Id = 8,
                    Category = "Islamic Studies",
                    QuestionText = "How many times a day do Muslims pray?",
                    Options = new List<Option>
                    {
                        new Option { Id = 1, Text = "3" },
                        new Option { Id = 2, Text = "4" },
                        new Option { Id = 3, Text = "5" },
                        new Option { Id = 4, Text = "6" }
                    },
                    CorrectOptionId = 3
                },

                // Simple Reasoning Questions (2)
                new Question {
                    Id = 9,
                    Category = "Simple Reasoning",
                    QuestionText = "If all cats are mammals and all mammals are animals, then all cats are?",
                    Options = new List<Option>
                    {
                        new Option { Id = 1, Text = "Animals" },
                        new Option { Id = 2, Text = "Plants" },
                        new Option { Id = 3, Text = "Birds" },
                        new Option { Id = 4, Text = "Fish" }
                    },
                    CorrectOptionId = 1
                },
                new Question {
                    Id = 10,
                    Category = "Simple Reasoning",
                    QuestionText = "What comes next: 2, 4, 6, 8, ?",
                    Options = new List<Option>
                    {
                        new Option { Id = 1, Text = "9" },
                        new Option { Id = 2, Text = "10" },
                        new Option { Id = 3, Text = "11" },
                        new Option { Id = 4, Text = "12" }
                    },
                    CorrectOptionId = 2
                }
            };
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Quiz()
        {
            var model = new QuizViewModel
            {
                Questions = GetQuestions(),
                UserAnswers = new Dictionary<int, int>()
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult SubmitQuiz(IFormCollection form)
        {
            var questions = GetQuestions();
            var userAnswers = new Dictionary<int, int>();
            var questionResults = new List<QuestionResult>();

            // Process user answers
            foreach (var question in questions)
            {
                var answerValue = form[$"answer_{question.Id}"].ToString();
                if (!string.IsNullOrEmpty(answerValue) && int.TryParse(answerValue, out int userAnswer))
                {
                    userAnswers[question.Id] = userAnswer;

                    bool isCorrect = userAnswer == question.CorrectOptionId;
                    questionResults.Add(new QuestionResult
                    {
                        Question = question,
                        UserAnswer = userAnswer,
                        IsCorrect = isCorrect
                    });
                }
                else
                {
                    // If no answer provided, mark as incorrect
                    questionResults.Add(new QuestionResult
                    {
                        Question = question,
                        UserAnswer = 0,
                        IsCorrect = false
                    });
                }
            }

            // Calculate score
            int score = questionResults.Count(q => q.IsCorrect);

            // Determine message based on score
            string message = GetResultMessage(score);

            var result = new QuizResult
            {
                Score = score,
                TotalQuestions = questions.Count,
                Message = message,
                QuestionResults = questionResults
            };

            return View("Result", result);
        }

        private string GetResultMessage(int score)
        {
            return score switch
            {
                10 => "Excellent! Perfect score! 🎉",
                8 or 9 => "Very Good! Outstanding performance! 🌟",
                6 or 7 => "Good! Well done! 👍",
                _ => "Keep practicing! You can do better! 💪"
            };
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}

