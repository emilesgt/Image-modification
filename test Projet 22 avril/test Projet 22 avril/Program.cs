using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;


namespace test_Projet_22_avril
{
    class Program
    {
        static void Main(string[] args)
        {
            int hauteur = 800;
            int largeur = 800;
            Image Img = new Image("bin\\debug\\coco.bmp");

            bool ShowMenu = true;
            int option = 1;
            while (ShowMenu)
            {
                Console.Clear();
                Console.WriteLine("Bienvenue sur le menu de modification de l'image, quelle filtre voulez-vous appliquer à l'image?\n\n");
                Console.WriteLine((option == 1 ? "-> " : "  ") + "1. Rotation");
                Console.WriteLine((option == 2 ? "-> " : "  ") + "2. Repoussage");
                Console.WriteLine((option == 3 ? "-> " : "  ") + "3. Renforcement des bords");
                Console.WriteLine((option == 4 ? "-> " : "  ") + "4. Flou");
                Console.WriteLine((option == 5 ? "-> " : "  ") + "5. Détection de contours");
                Console.WriteLine((option == 6 ? "-> " : "  ") + "6. Miroir");
                Console.WriteLine((option == 7 ? "-> " : "  ") + "7. Fractale");
                Console.WriteLine((option == 8 ? "-> " : "  ") + "8. Quitter");
                ConsoleKeyInfo keyInfo = Console.ReadKey();
                if (keyInfo.Key == ConsoleKey.UpArrow)
                {
                    option = (option - 1) < 1 ? 8 : option - 1;
                }
                else if (keyInfo.Key == ConsoleKey.DownArrow)
                {
                    option = (option + 1) > 8 ? 1 : option + 1;
                }
                else if (keyInfo.Key == ConsoleKey.Enter)
                {
                    switch (option)
                    {
                        case 1:
                            Console.WriteLine("Vous avez sélectionné : Rotation");
                            Img.Rotate90DegreesClockwise();
                            break;
                        case 2:
                            Console.WriteLine("Vous avez sélectionné : Repoussage");
                            Img.Embossing();
                            break;
                        case 3:
                            Console.WriteLine("Vous avez sélectionné : Renforcement des bords");
                            Img.RenforcerBords();
                            break;
                        case 4:
                            Console.WriteLine("Vous avez sélectionné : Flou");
                            Img.AppliquerFlouImportant();
                            break;
                        case 5:
                            Console.WriteLine("Vous avez sélectionné : Détection de contours");
                            Img.DetectEdges();
                            break;
                        case 6:
                            Console.WriteLine("Vous avez sélectionné : Miroir");
                            Img.Miroir();
                            break;
                        case 7:
                            Pixel[,] fractalePixels = Fractale(hauteur, largeur);
                            byte[] imageBytes = From_Image_To_File2(fractalePixels, largeur, hauteur);
                            break;
                        case 8:
                            ShowMenu = false;
                            break;
                        default:
                            Console.WriteLine("Option invalide, veuillez réessayer.");
                            break;
                    }
                }
            }
        }
        public static Pixel[,] Fractale(int hauteur, int largeur)
        {
            Pixel[,] fractale = new Pixel[largeur, hauteur];
            int iteMax = 70;
            Complex c, z;
            double tmp;
            int k;
            for (int i = 0; i < hauteur; i++)
            {
                for (int j = 0; j < largeur; j++)
                {
                    c = new Complex((double)j / largeur * 4 - 2, (double)i / hauteur * 4 - 2);
                    z = new Complex(0, 0);
                    k = 0;

                    do
                    {
                        tmp = z.Real;
                        z = new Complex(z.Real * z.Real - z.Imaginary * z.Imaginary + c.Real, 2 * z.Imaginary * tmp + c.Imaginary);
                        k++;
                    } while (z.Magnitude < 2 && k < iteMax);

                    // Convertir la valeur k en une couleur pour le pixel
                    byte valeurPixel = Convert.ToByte(k * 255 / iteMax);
                    fractale[j, i] = new Pixel(valeurPixel, 0, 0);
                }
            }
            return fractale;
        }
        public static byte[] From_Image_To_File2(Pixel[,] mat, int largeur, int hauteur)
        {
            int TailleHeader = 54;
            int nbBytes = TailleHeader + largeur * hauteur * 3;

            byte[] retour = new byte[TailleHeader + largeur * hauteur * 3];
            retour[0] = 66;
            retour[1] = 77;
            byte[] TabTailleFichier = BitConverter.GetBytes(nbBytes);
            byte[] TabTailleHeader = BitConverter.GetBytes(TailleHeader);
            byte[] TabTailleHeader2 = BitConverter.GetBytes(TailleHeader - 14);
            byte[] longueurTab = BitConverter.GetBytes(largeur);
            byte[] hauteurTab = BitConverter.GetBytes(hauteur);
            byte[] TailleImage = BitConverter.GetBytes(largeur * hauteur * 3);
            for (int i = 0; i < 4; i++)
            {
                retour[i + 2] = TabTailleFichier[i];
                retour[i + 10] = TabTailleHeader[i];
                retour[i + 14] = TabTailleHeader2[i];
                retour[i + 18] = longueurTab[i];
                retour[i + 22] = hauteurTab[i];
                retour[i + 34] = TailleImage[i];
            }
            for (int i = 6; i < 10; i++)
            {
                retour[i] = 0;
            }
            retour[26] = 1;
            retour[27] = 0;
            retour[28] = 24;
            for (int i = 29; i < 34; i++)
            {
                retour[i] = 0;
            }
            for (int i = 38; i < 54; i++)
            {
                retour[i] = 0;
            }

            int position = 54;
            for (int j = 0; j < hauteur; j++)
            {
                for (int i = 0; i < largeur; i++)
                {
                    if (position + 2 < retour.Length)
                    {
                        retour[position] = mat[i, j].B;
                        retour[position + 1] = mat[i, j].G;
                        retour[position + 2] = mat[i, j].R;
                        position += 3;
                    }
                    else
                    {
                        // Gérer le dépassement de tableau
                        return null;
                    }
                }
            }
            return retour;
        }
    }
}
