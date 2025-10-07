namespace Quiz_platfrom.Models {
    public class QuizAttempt {

        public int Id { get; set; }
        public int UserId { get; set; }            // FK to AspNetUsers.Id (string if Identity)
        public string Topic { get; set; }
        public string QuestionIdsJson { get; set; }   // JSON array of question IDs saved at start
        public DateTime StartUtc { get; set; }
        public DateTime? CompletedUtc { get; set; }
        public int DurationMinutes { get; set; }      // e.g. 10
        public int Score { get; set; }
        public int TotalQuestions { get; set; }
        public bool TimedOut { get; set; }
    }
}
