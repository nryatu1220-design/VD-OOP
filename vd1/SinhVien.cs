using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace vd1
{
    public class SinhVien
    {
        //Field
        private string maSo;
        private string hoTen;
        //Propoties
        public string MaSo
        {
            get
            {
                return maSo;
            }
            set
            {
                maSo = value;
            }
        }
        public string HoTen
        {
            get
            {
                return hoTen;
            }
            set
            {
                hoTen = value;
            }
        }
        public SinhVien(string maSo, string hoTen)
        {
            this.maSo = maSo;
            this.hoTen = hoTen;
        }
        //public void InThongTin()
        //{
        //    Console.WriteLine("MaSo:"+maSo+"\t"+"Họ và tên:"+hoTen);

        //}

        public string InThongTin()
        {
            return $"MaSo:{maSo}-HoTen{hoTen}";
        }
    }
}
