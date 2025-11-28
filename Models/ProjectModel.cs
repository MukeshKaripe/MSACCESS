namespace MSACCESS.Models
{
    public class ProjectModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string County { get; set; }
        public string Local { get; set; }
        public DateTime BidOpenDate { get; set; }
        public string Status { get; set; }
        public string City { get; set; }
        public string AssignedTo { get; set; }
    }
}
