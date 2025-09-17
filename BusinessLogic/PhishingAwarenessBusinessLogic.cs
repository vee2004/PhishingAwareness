using System;
using System.Collections.Generic;
using PhishingAwareness.DataAccess;
using PhishingAwareness.Models;

namespace PhishingAwareness.BusinessLogic
{
    public class PhishingAwarenessBusinessLogic
    {
        private readonly PhishingAwarenessDataAccess _dataAccess;

        public PhishingAwarenessBusinessLogic(PhishingAwarenessDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public void SaveUserInput(UserInputModel input)
        {
            if (string.IsNullOrWhiteSpace(input.TextAnswer) && input.AnswerType == "T")
            {
                throw new Exception("All answers are mandatory before saving the data.");
            }
            if (!input.IsAgreed)
            {
                throw new Exception("You must agree to the terms.");
            }

            _dataAccess.SaveUserInput(input);
        }

        public int GetVideoID(int instanceId)
        {
            return _dataAccess.GetVideoID(instanceId);
        }

        public IEnumerable<VideoDetailsModel> GetVideoDetails(int vid, int masterId)
        {
            return _dataAccess.GetVideoDetails(vid, masterId);
        }
    }
}