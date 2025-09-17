namespace PhishingAwareness.Models
{
    public class VideoIdModel
    {
        public int VideoID { get; set; }
    }

    public class VideoDetailsModel
    {
        public int VideoID { get; set; }
        public int TOID { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
        // Add other properties from your stored procedure here
    }

    public class UserInputModel
    {
        public int InstanceID { get; set; }
        public int QID { get; set; }
        public string AnswerType { get; set; }
        public string TextAnswer { get; set; }
        public bool IsAgreed { get; set; }
    }
}