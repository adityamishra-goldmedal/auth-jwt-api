namespace AuthJwtAPI.Models
{
    public class QrDetail
    {
        public string ProductType { get; set; }
        public int QCGID { get; set; }
        public int QCGDID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string QRCodeData { get; set; }
        public int QRCountData { get; set; }
        public int VendorId { get; set; }
        public string UserEmailid { get; set; }
        public int ItemId { get; set; }
        public int QRDetailsCount { get; set; }
        public int GMQRCount { get; set; }
        public string Warehouse { get; set; }
        public string InWarehouse { get; set; }
        public string Status { get; set; }
        public string RequestNo { get; set; }
        public DateTime? ModifyDate { get; set; }
    }
}
