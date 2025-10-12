using System;

namespace ElectionDPApp.Models
{
    public class VoterRecord
    {
        public int VoterID { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string PartySupported { get; set; }
        public int VotesCast { get; set; }
        public string Region { get; set; }
        public double CampaignSpending { get; set; }
        public string PollingStation { get; set; }
    }
}
