using System.ComponentModel.DataAnnotations.Schema;

namespace ORS_Web.Models
{
    [Table("Tbl_UploadFile_Cargo")]
    public class UploadFileCargo
    {
        [Column("Id")]
        public int Id { get; set; }

        [Column("Transnum")]
        public string TransNum { get; set; }

        [Column("UploadBy")]
        public string UploadBy { get; set; }

        [Column("FileLink")]
        public string FileLink { get; set; }

        [Column("Date Uploaded")]
        public DateTime DateUploaded { get; set; }
        
    }
}