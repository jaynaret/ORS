using System.ComponentModel.DataAnnotations.Schema;

namespace ORS_Web.Models
{
    [Table("Tbl_Cargo_Label_InvoicePacking")]
    public class InvoicePacking
    {
        [Column("ID")]
        public int Id { get; set; }

        [Column("Transnum")]
        public string TransNum { get; set; }

        [Column("Cargo_Filelink")]
        public string FileLink { get; set; }

        [Column("Requestor")]
        public string PEZAIncharge { get; set; }

        [Column("Date_Requested")]
        public DateTime DateUploaded { get; set; }
    }
}
