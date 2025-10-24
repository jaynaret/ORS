using System.ComponentModel.DataAnnotations.Schema;

namespace ORS_Web.Models
{
    [Table("OtherFilesUploads")]
    public class OtherFiles
    {
        [Column("ID")]
        public long Id { get; set; }

        [Column("Transnum")]
        public string TransNum { get; set; }

        [Column("FileLink")]
        public string FileLink { get; set; }

        [Column("UploadBy")]
        public string UploadBy { get; set; }

        [Column("Date Uploaded")]
        public DateTime DateUploaded { get; set; }
        
    }
}
