using System.ComponentModel.DataAnnotations.Schema;

namespace ORS_Web.Models
{
    [Table("Tbl_LOA_Application")]
    public class LOAApplication
    {
        [Column("ID")]
        public int Id { get; set; }

        [Column("Transnum")]
        public string TransNum { get; set; }

        [Column("PEZA Incharge")]
        public string PEZAIncharge { get; set; }

        [Column("FileLink")]
        public string FileLink { get; set; }

        [Column("Date Uploaded")]
        public DateTime DateUploaded { get; set; }
    }
}
