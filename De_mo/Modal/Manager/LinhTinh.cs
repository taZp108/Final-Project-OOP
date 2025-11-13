using LTHDT.Modal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LTHDT.Modal
{
    internal class LinhTinh : Singleton<LinhTinh>
    {
        public bool KiemTraTenDangNhap(string input)
        {

            bool hasLetter = false, hasDigit = false, hasSpecialChar = false;


            string vietnameseChars = "àáạảãâầấậẩẫăằắặẳẵèéẹẻẽêềếệểễìíịỉĩòóọỏõôồốộổỗơờớợởỡùúụủũưừứựửữỳýỵỷỹđ"
                                   + "ÀÁẠẢÃÂẦẤẬẨẪĂẰẮẶẲẴÈÉẸẺẼÊỀẾỆỂỄÌÍỊỈĨÒÓỌỎÕÔỒỐỘỔỖƠỜỚỢỞỠÙÚỤỦŨƯỪỨỰỬỮỲÝỴỶỸĐ";

            foreach (char c in input)
            {
                if (char.IsWhiteSpace(c))
                    return false;

                if (char.IsLetter(c))
                    hasLetter = true;

                if (char.IsDigit(c))
                    hasDigit = true;

                if (!char.IsLetterOrDigit(c))
                    hasSpecialChar = true;

                if (vietnameseChars.Contains(c))
                    return false;
            }
            if (hasLetter && hasDigit && hasSpecialChar)
                return input.Length >= 8;
            return false;
        }

        public void XuLyChuoi(ref string text)
        {
            text = text.ToLower().Trim();
            string temp = "";
            bool hople = true;
            foreach (char i in text)
            {
                if (hople && i != ' ')
                {
                    temp += char.ToUpper(i);
                    hople = !hople;
                    continue;
                }
                if (i == ' ' && hople != true)
                {
                    temp += i;
                    hople = !hople;
                    continue;
                }
                if (i != ' ')
                    temp += i;
            }
            text = temp;
        }

        public  bool KiemTraDongNhat(string pw1, string pw2)
        {
            return pw1 == pw2;
        }

        public  bool KiemTraTuoi(DateTime ngaysinh)
        {
            int tuoi = DateTime.Now.Year - ngaysinh.Year;
            return tuoi > 18 && tuoi < 100;
        }

        public  bool KiemTraSDT(string sdt)
        {
            if (string.IsNullOrEmpty(sdt))
                return false;
            if (sdt.Length < 10 || sdt.Length > 11)
                return false;
            foreach (char i in sdt)
            {
                if (!char.IsDigit(i))
                    return false;
            }
            return true;
        }

        public bool KiemTraTonTaiId<T>(ref int Id, string TId, List<T> DanhSach) where T : IIdentifiable
        {
            if(!ParseManager.Instance.IntParse(ref Id, TId)) return false;

            foreach(T i in DanhSach)
            {
                if(i.Id == Id) return false;
            }
            return true;
        }
        public bool KiemTraTonTaiId<T>(ref int Id, string TId, List<T> DanhSach, int BeforeId) where T : IIdentifiable
        {
            if (!ParseManager.Instance.IntParse(ref Id, TId)) return false;

            foreach (T i in DanhSach)
            {
                if (i.Id == Id && i.Id != BeforeId) return false;
            }
            return true;
        }

        public bool KiemTraGia(ref double Gia, string TGia)
        {
            return ParseManager.Instance.DoubleParse(ref Gia, TGia);
        }
        public bool KiemTraLuong(ref double Gia, string TGia)
        {
            return ParseManager.Instance.DoubleParse(ref Gia, TGia);
        }

        public bool KiemTraEnum<T>(ref T e, string Te) where T : struct, Enum
        {
            return ParseManager.Instance.EnumParse<T>(ref e, Te);
        }


        public Image ChuyenAnh(byte[] byteArray)
        {
            using (MemoryStream ms = new MemoryStream(byteArray))
            {
                return Image.FromStream(ms);
            }
        }
        public string stringhash(string s)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(s));
                return Convert.ToBase64String(bytes);
            }
        }


        public int inthash(string s)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(s));
                return Math.Abs(BitConverter.ToInt32(bytes, 0));
            }
        }

    }
}
