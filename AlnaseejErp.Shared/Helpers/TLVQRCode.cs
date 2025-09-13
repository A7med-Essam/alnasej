using System.Drawing;
using QRCoder;
using System.Text;
using System;
using System.Collections.Generic;

namespace AlnaseejErp.Shared.Helpers
{
    public class TLVQRCode
    {
        byte[] Seller;
        byte[] VatNo;
        byte[] dateTime;
        byte[] Total;
        byte[] Tax;

        public TLVQRCode(String Seller, String TaxNo, DateTime dateTime, Double Total, Double Tax)
        {
            this.Seller = Encoding.UTF8.GetBytes(Seller);
            this.VatNo = Encoding.UTF8.GetBytes(TaxNo);
            this.dateTime = Encoding.UTF8.GetBytes(dateTime.ToString("yyyy-MM-ddTHH:mm:ssZ"));
            this.Total = Encoding.UTF8.GetBytes(Total.ToString());
            this.Tax = Encoding.UTF8.GetBytes(Tax.ToString());
        }

        private String GetasText(int Tag, byte[] Value)
        {
            return (Tag).ToString("X2") + (Value.Length).ToString("X2") + BitConverter.ToString(Value).Replace("-", string.Empty);
        }

        private byte[] GetBytes(int id, byte[] Value)
        {
            byte[] val = new byte[2 + Value.Length];
            val[0] = (byte)id;
            val[1] = (byte)Value.Length;
            Value.CopyTo(val, 2);
            return val;
        }

        private String getString()
        {
            String TLV_Text = "";
            TLV_Text += this.GetasText(1, this.Seller);
            TLV_Text += this.GetasText(2, this.VatNo);
            TLV_Text += this.GetasText(3, this.dateTime);
            TLV_Text += this.GetasText(4, this.Total);
            TLV_Text += this.GetasText(5, this.Tax);
            return TLV_Text;
        }

        public override string ToString()
        {
            return this.getString();
        }

        public String ToBase64()
        {
            List<byte> TLV_Bytes = new List<byte>();
            TLV_Bytes.AddRange(GetBytes(1, this.Seller));
            TLV_Bytes.AddRange(GetBytes(2, this.VatNo));
            TLV_Bytes.AddRange(GetBytes(3, this.dateTime));
            TLV_Bytes.AddRange(GetBytes(4, this.Total));
            TLV_Bytes.AddRange(GetBytes(5, this.Tax));
            return Convert.ToBase64String(TLV_Bytes.ToArray());
        }

        public Bitmap toQrCode(int width = 250, int height = 250)
        {
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(this.ToBase64(), QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap QrCode = qrCode.GetGraphic(20);

            return QrCode;
        }
    }
}