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
    public class Program
    {
        static void Main(string[] args)
        {
            // Chargement de l'image originale
            Image Im = new Image("coco.bmp");
            // Création d'une copie de l'image originale

            int hauteur = 800;
            int largeur = 800;

            string[] options = { "Repoussage", "Rotation", "Détection des contours", "Renforcement des bords", "Fractale", "Nuance de gris", "Flou", "Changement de taille", "Pixeliser l'image (innovation)","Puzzle de l'image (innovation)","Image en négatif","Quitter" };
            int selectedIndex = 0;
            bool menu = true;

            while (menu)
            {
                Console.Clear();

                // Affichage du menu
                for (int i = 0; i < options.Length; i++)
                {
                    if (i == selectedIndex)
                    {
                        Console.BackgroundColor = ConsoleColor.Gray;
                        Console.ForegroundColor = ConsoleColor.Black;
                    }
                    else
                    {
                        Console.BackgroundColor = ConsoleColor.Black;
                        Console.ForegroundColor = ConsoleColor.Gray;
                    }
                    Console.WriteLine(options[i]);
                }

                // Lecture de la touche appuyée
                ConsoleKeyInfo key = Console.ReadKey(true);

                // Déplacement du curseur en haut ou en bas
                if (key.Key == ConsoleKey.UpArrow)
                {
                    selectedIndex = (selectedIndex == 0) ? options.Length - 1 : selectedIndex - 1;
                }
                else if (key.Key == ConsoleKey.DownArrow)
                {
                    selectedIndex = (selectedIndex == options.Length - 1) ? 0 : selectedIndex + 1;
                }
                // Exécution de l'action correspondante
                else if (key.Key == ConsoleKey.Enter)
                {
                    Console.Clear();
                    switch (selectedIndex)
                    {
                        case 0:
                            Repousse_l_image(Im);
                            break;
                        case 1:
                            Console.WriteLine("De quel angle souhaitez-vous tourner votre image?");
                            int angle = LireChoix();
                            Tourne_Image(angle, Im);
                            break;
                        case 2:
                            Detecte_les_contours(Im);
                            break;
                        case 3:
                            Renforce_Les_Bords(Im);
                            break;
                        case 4:
                            Fais_Une_Fractale(hauteur, largeur);
                            break;
                        case 5:
                            CinquanteNuancesDeGris(Im);
                            break;
                        case 6:
                            Flou(Im);
                            break;
                        case 7:
                            AggrandisLimage(Im);
                            break;
                        case 8:
                            PixeliserImage(Im);
                            break;
                        case 9:
                            PuzzeImage(Im);
                            break;
                        case 10:
                            NegatifImage(Im);
                            break;
                        case 11:
                            menu = false;
                            return;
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

        static int LireChoix()
        {
            int choix;
            while (!int.TryParse(Console.ReadLine(), out choix))
            {
                Console.WriteLine("Veuillez entrer un nombre valide.");
                Console.Write("Choisissez une option en entrant le numéro correspondant : ");
            }
            return choix;
        }

        public static void Fais_Une_Fractale(int hauteur, int largeur)
        {
            Pixel[,] fractalePixels = Fractale(hauteur, largeur);

            // Générer et enregistrer le fichier BMP
            byte[] imageBytes = From_Image_To_File2(fractalePixels, largeur, hauteur);
            if (imageBytes != null)
            {
                File.WriteAllBytes("Sortie.bmp", imageBytes);
                Process.Start("Sortie.bmp");
            }
            Console.ReadKey();
        }

        public static void AggrandisLimage(Image Im)
        {   
            Console.WriteLine("De quel facteur voulez vous aggrandir l'image?");
            int facteur = int.Parse(Console.ReadLine());
            Im.RedimentionnerImage(facteur);

            byte[] test = Im.From_Image_To_File();
            File.WriteAllBytes("Sortie.bmp", test);
            Process.Start("Sortie.bmp");
        }

        public static void Tourne_Image(int angle, Image Im)
        {
            Im.RotationDeLimage(30);

            byte[] test = Im.From_Image_To_File();
            File.WriteAllBytes("Sortie.bmp", test);
            Process.Start("Sortie.bmp");
        }

        public static void Repousse_l_image(Image Im)
        {
            Im.Repoussage();

            byte[] test = Im.From_Image_To_File();
            File.WriteAllBytes("Sortie.bmp", test);
            Process.Start("Sortie.bmp");
        }

        public static void Detecte_les_contours(Image Im)
        {
            Im.DetecterLesContours();
            byte[] test = Im.From_Image_To_File();
            File.WriteAllBytes("Sortie.bmp", test);
            Process.Start("Sortie.bmp");
        }

        public static void Renforce_Les_Bords(Image Im)
        {
            Im.RenforcerBords();

            byte[] test = Im.From_Image_To_File();
            File.WriteAllBytes("Sortie.bmp", test);
            Process.Start("Sortie.bmp");

        }
        public static void PixeliserImage(Image Im)
        {
            Console.WriteLine("Combien de pixels voulez vous grouper ?");
            int x = Convert.ToInt32(Console.ReadLine());
            Im.PixeliserImage(x);

            byte[] test = Im.From_Image_To_File();
            File.WriteAllBytes("Sortie.bmp", test);
            Process.Start("Sortie.bmp");

        }
        public static void PuzzeImage(Image Im)
        {
            Im.Puzzle();

            byte[] test = Im.From_Image_To_File();
            File.WriteAllBytes("Sortie.bmp", test);
            Process.Start("Sortie.bmp");

        }
        public static void NegatifImage(Image Im)
        {
            
            Im.NegatifImage();

            byte[] test = Im.From_Image_To_File();
            File.WriteAllBytes("Sortie.bmp", test);
            Process.Start("Sortie.bmp");

        }
        public static void CinquanteNuancesDeGris(Image Im)
        {
            Im.Nuances_de_gris();

            byte[] test = Im.From_Image_To_File();
            File.WriteAllBytes("Sortie.bmp", test);
            Process.Start("Sortie.bmp");
        }

        public static void Flou(Image Im)
        {
            Image Im2 = Im;
            Im.AppliquerFlou();

            byte[] test = Im.From_Image_To_File();
            File.WriteAllBytes("Sortie.bmp", test);
            Process.Start("Sortie.bmp");
        }
    }
}




