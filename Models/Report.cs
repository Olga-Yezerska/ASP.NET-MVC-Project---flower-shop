namespace Project.Models
{
    public class Report
    {
        protected int reportId;
        private string title;
        private string description;
        private string type;
       
        public int ReportId
        {
            get
            {
                return reportId;
            }
            set
            {
                reportId = value;
            }
        }
        public string Title
        {
            get
            {
                return title;
            }
            set
            {
                title = value;
            }
        }
        public string Description
        {
            get
            {
                return description;
            }
            set
            {
                description = value;
            }
        }
        public string Type
        {
            get
            {
                return type;
            }
            set
            {
                type = value;
            }
        }

    }
}
