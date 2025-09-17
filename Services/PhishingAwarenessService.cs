using System.Collections.Generic;
using PhishingAwareness.BusinessLogic;
using PhishingAwareness.Models;

namespace PhishingAwareness.Services
{
    public class PhishingAwarenessService
    {
        private readonly PhishingAwarenessBusinessLogic _businessLogic;

        public PhishingAwarenessService(PhishingAwarenessBusinessLogic businessLogic)
        {
            _businessLogic = businessLogic;
        }

        public void SaveUserInput(UserInputModel input)
        {
            _businessLogic.SaveUserInput(input);
        }

        public int GetVideoID(int instanceId)
        {
            return _businessLogic.GetVideoID(instanceId);
        }

        public IEnumerable<VideoDetailsModel> GetVideoDetails(int vid, int masterId)
        {
            return _businessLogic.GetVideoDetails(vid, masterId);
        }
    }
}