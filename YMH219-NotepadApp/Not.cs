using System;
using System.Collections.Generic;
using System.Text;

namespace YMH219_NotepadApp
{
    public class Not
    {
        public string Baslik { get; set; } = String.Empty;
        public string Icerik { get; set; } = String.Empty;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

        public override string ToString()
        {
            return $"Başlık: {Baslik}, Düzenleme Tarihi: {DuzenlemeTarihi}";
        }
    }
}
