using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;
using System.ComponentModel.Design;

namespace test_Projet_22_avril
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void Test()
        {
            TestPuzzle();
            TestRenforcementDesBords();
            TestRotationImage();
            TestAgrandissement();
        }
        public void TestPuzzle()
        {
            Image Im = new Image("coco.bmp");
            Im.Puzzle();
            byte[] test = Im.From_Image_To_File();
            File.WriteAllBytes("Sortie.bmp", test);

            Image Sortie = new Image("Sortie.bmp");

            Image Im2 = new Image("test.bmp");
            for (int i = 0; i < Im.Mat.GetLength(0); i++)
            {
                for (int j = 0; j < Im.Mat.GetLength(1); j++)
                {
                    Assert.AreEqual(Im2.Mat[i, j].R, Sortie.Mat[i, j].R);
                    Assert.AreEqual(Im2.Mat[i, j].B, Sortie.Mat[i, j].B);
                    Assert.AreEqual(Im2.Mat[i, j].G, Sortie.Mat[i, j].G);
                }
            }

        }
        public void TestRenforcementDesBords()
        {
            Image Im = new Image("coco.bmp");
            Im.RenforcerBords();
            byte[] test = Im.From_Image_To_File();
            File.WriteAllBytes("Sortie.bmp", test);

            Image Sortie = new Image("Sortie.bmp");

            Image Im2 = new Image("lac.bmp");
            for (int i = 0; i < Im.Mat.GetLength(0); i++)
            {
                for (int j = 0; j < Im.Mat.GetLength(1); j++)
                {
                    Assert.AreEqual(Im2.Mat[i, j].R, Sortie.Mat[i, j].R);
                    Assert.AreEqual(Im2.Mat[i, j].B, Sortie.Mat[i, j].B);
                    Assert.AreEqual(Im2.Mat[i, j].G, Sortie.Mat[i, j].G);
                }
            }
        }
        public void TestRotationImage()
        {
            Image Im = new Image("coco.bmp");
            Im.RotationDeLimage(30);
            byte[] test = Im.From_Image_To_File();
            File.WriteAllBytes("Sortie.bmp", test);

            Image Sortie = new Image("Sortie.bmp");

            Image Im2 = new Image("blanc.bmp");
            for (int i = 0; i < Im.Mat.GetLength(0); i++)
            {
                for (int j = 0; j < Im.Mat.GetLength(1); j++)
                {
                    Assert.AreEqual(Im2.Mat[i, j].R, Sortie.Mat[i, j].R);
                    Assert.AreEqual(Im2.Mat[i, j].B, Sortie.Mat[i, j].B);
                    Assert.AreEqual(Im2.Mat[i, j].G, Sortie.Mat[i, j].G);
                }
            }
        }
        public void TestAgrandissement()
        {
            Image Im = new Image("coco.bmp");
            Im.RedimentionnerImage(3);
            byte[] test = Im.From_Image_To_File();
            File.WriteAllBytes("Sortie.bmp", test);

            Image Sortie = new Image("Sortie.bmp");

            Image Im2 = new Image("lacBis.bmp");
            for (int i = 0; i < Im.Mat.GetLength(0); i++)
            {
                for (int j = 0; j < Im.Mat.GetLength(1); j++)
                {
                    Assert.AreEqual(Im2.Mat[i, j].R, Sortie.Mat[i, j].R);
                    Assert.AreEqual(Im2.Mat[i, j].B, Sortie.Mat[i, j].B);
                    Assert.AreEqual(Im2.Mat[i, j].G, Sortie.Mat[i, j].G);
                }
            }
        }
    }
}
