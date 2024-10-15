using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace test_Projet_22_avril
{
    public class Pixel
    {
        private byte r;
        private byte g;
        private byte b;

        public Pixel(byte r, byte g, byte b)
        {
            this.r = r;
            this.g = g;
            this.b = b;
        }
        public byte R
        {
            get { return r; }
            set { r = value; }
        }
        public byte G
        {
            get { return g; }
            set { g = value; }
        }
        public byte B
        {
            get { return b; }
            set { b = value; }
        }
        /// <summary>
        /// Clone un pixel
        /// </summary>
        /// <param name="copie"></param>
        public void Clonage(Pixel copie)
        {
            b = copie.B;
            r = copie.R;
            g = copie.G;
        }
        /// <summary>
        /// Définition des opérateurs pour les complexes
        /// </summary>
        /// <param name="pixel"></param>
        /// <param name="scalar"></param>
        /// <returns></returns>
        public static Pixel operator *(Pixel pixel, double scalar)
        {
            return new Pixel((byte)(pixel.R * scalar), (byte)(pixel.G * scalar), (byte)(pixel.B * scalar));
        }

        public static Pixel operator *(double scalar, Pixel pixel)
        {
            return pixel * scalar;
        }

        public static Pixel operator +(Pixel pixel1, Pixel pixel2)
        {
            return new Pixel((byte)(pixel1.R + pixel2.R), (byte)(pixel1.G + pixel2.G), (byte)(pixel1.B + pixel2.B));
        }
    }
}
