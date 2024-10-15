using System;
using System.Diagnostics;
using System.IO;

namespace test_Projet_22_avril
{
    class Image
    {
        private Pixel[,] mat;
        private string type;
        private int nbBytes;
        private int TailleHeader;
        public int largeur;
        public int hauteur;
        public Image(string chemin)
        {
            byte[] tab = File.ReadAllBytes(chemin);
            int[] tab0 = { tab[2], tab[3], tab[4], tab[5] };
            type = Convert.ToString(Convert.ToChar(tab[0])) + Convert.ToString(Convert.ToChar(tab[1]));
            int[] tab1 = { tab[10], tab[11], tab[12], tab[13] };
            TailleHeader = Convertir_Endian_To_Int(tab1);
            int[] tab2 = { tab[18], tab[19], tab[20], tab[21] };
            largeur = Convertir_Endian_To_Int(tab2);
            int[] tab3 = { tab[22], tab[23], tab[24], tab[25] };
            hauteur = Convertir_Endian_To_Int(tab3);
            int nbEnI = 0;
            int nbEnJ = 0;
            nbEnI = largeur % 4;
            nbEnJ = hauteur % 4;
            Pixel[,] matNoire = new Pixel[largeur + nbEnI, hauteur + nbEnJ];
            for (int i = 0; i < largeur; i++)
            {
                for (int j = 0; j < hauteur; j++)
                {
                    matNoire[i, j] = new Pixel(0, 0, 0);
                }
            }
            nbBytes = Convertir_Endian_To_Int(tab0) + 3 * nbEnI + 3 * nbEnJ;
            int a = TailleHeader;
            for (int j = 0; j < matNoire.GetLength(1); j++)
            {
                for (int i = 0; i < matNoire.GetLength(0); i++)
                {
                    if (!(i >= largeur || j >= hauteur))
                    {
                        matNoire[i, j] = new Pixel(tab[a + 2], tab[a + 1], tab[a]);
                        a = a + 3;
                    }
                }
            }
            largeur = matNoire.GetLength(0);
            hauteur = matNoire.GetLength(1);
            mat = matNoire;
        }
        public Image(int largeur, int hauteur)
        {
            this.largeur = largeur;
            this.hauteur = hauteur;
            mat = new Pixel[largeur, hauteur];
        }
        public Pixel[,] Mat
        {
            get { return mat; }
        }
        public void Miroir()
        {
            for (int i = 0; i < largeur / 2; i++)
            {
                for (int j = 0; j < hauteur; j++)
                {
                    Pixel Temp = new Pixel(0, 0, 0);
                    Temp.Clone(mat[largeur - i - 1, j]);
                    mat[largeur - i - 1, j].Clone(mat[i, j]);
                    mat[i, j].Clone(Temp);
                }
            }

            for (int i = largeur / 2; i < largeur; i++)
            {
                for (int j = hauteur / 2; j < hauteur / 2; j++)
                {
                    mat[i, j].G = 0;
                    mat[i, j].R = 255;
                    mat[i, j].B = 100;
                }
            }
        }
        public void ImageToMultide4()
        {
            int nbEnI = 0;
            int nbEnJ = 0;
            if (largeur % 4 != 0)
            {
                nbEnI = 4 - (largeur % 4);
            }
            if (hauteur % 4 != 0)
            {
                nbEnJ = 4 - (hauteur % 4);
            }

            Pixel[,] mat2 = new Pixel[largeur + nbEnI, hauteur + nbEnJ];
            for (int i = 0; i < largeur + nbEnI; i++)
            {
                for (int j = 0; j < hauteur + nbEnJ; j++)
                {
                    if (i < largeur && j < hauteur)
                    {
                        mat2[i, j] = mat[i, j];
                    }
                    else
                    {
                        // Remplir les pixels supplémentaires avec du noir
                        mat2[i, j] = new Pixel(0, 0, 0);
                    }
                }
            }

            // Mettre à jour la matrice de pixels
            mat = mat2;
            // Mettre à jour les dimensions
            largeur += nbEnI;
            hauteur += nbEnJ;
        }
        public void Nuances_de_gris()
        {
            for (int i = 0; i < largeur; i++)
            {
                for (int j = 0; j < hauteur; j++)
                {
                    int moy = (mat[i, j].B + mat[i, j].G + mat[i, j].R) / 3;
                    mat[i, j].B = (byte)moy;
                    mat[i, j].G = (byte)moy;
                    mat[i, j].R = (byte)moy;
                }
            }
        }
        public int Convertir_Endian_To_Int(int[] tab)
        {
            int retour = 0;
            for (int i = tab.Length - 1; i >= 0; i--)
            {
                retour += Convert.ToInt32(Math.Pow(256, i) * tab[i]);
            }
            return retour;
        }
        public byte[] Convertir_Int_To_Endian(int valeur)
        {
            byte[] retour = new byte[4];
            for (int i = 3; i >= 0; i--)
            {
                int j = 0;
                while (valeur - Math.Pow(256, i) * j >= 0)
                {
                    retour[i] = (byte)j;
                    j++;
                }
                valeur -= Convert.ToInt32(retour[i] * Math.Pow(256, i));
            }
            return retour;
        }
        public byte[] From_Image_To_File()
        {
            byte[] retour = new byte[TailleHeader + largeur * hauteur * 3];
            retour[0] = 66;
            retour[1] = 77;
            byte[] TabTailleFichier = Convertir_Int_To_Endian(nbBytes);
            byte[] TabTailleHeader = Convertir_Int_To_Endian(TailleHeader);
            byte[] TabTailleHeader2 = Convertir_Int_To_Endian(TailleHeader - 14);
            byte[] longueurTab = Convertir_Int_To_Endian(largeur);
            byte[] hauteurTab = Convertir_Int_To_Endian(hauteur); // Correction: Utilisez la variable hauteurTab
            byte[] TailleImage = Convertir_Int_To_Endian(largeur * hauteur * 3);
            for (int i = 0; i < TabTailleFichier.Length; i++)
            {
                retour[i + 2] = TabTailleFichier[i];
                retour[i + 10] = TabTailleHeader[i];
                retour[i + 14] = TabTailleHeader2[i];
                retour[i + 18] = longueurTab[i];
                retour[i + 22] = hauteurTab[i]; // Correction: Utilisez la variable hauteurTab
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
                    // Vérifiez que les indices ne dépassent pas les limites
                    if (position + 2 < retour.Length)
                    {
                        retour[position] = mat[i, j].B;
                        retour[position + 1] = mat[i, j].G;
                        retour[position + 2] = mat[i, j].R;
                        position += 3;
                    }
                    else
                    {
                        // Gérer le dépassement de tableau (facultatif)
                        // Vous pouvez choisir de sortir de la boucle ou de prendre d'autres mesures nécessaires.
                        // break; // Pour sortir de la boucle
                        // return null; // Pour retourner null
                    }
                }
            }
            return retour;
        }
        public byte[] From_Image_To_File2(Pixel[,] mat, int largeur, int hauteur)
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
        public void RotateImage(double angle)
        {
            // Convertir l'angle en radians
            double radians = angle * Math.PI / 180.0;

            // Calculer le centre de l'image
            double centerX = largeur / 2.0;
            double centerY = hauteur / 2.0;

            // Créer une nouvelle matrice pour stocker les pixels après rotation
            Pixel[,] rotatedMat = new Pixel[largeur, hauteur];

            // Parcourir chaque pixel de l'image d'origine
            for (int x = 0; x < largeur; x++)
            {
                for (int y = 0; y < hauteur; y++)
                {
                    // Translate and rotate the pixel coordinates
                    double newX = (x - centerX) * Math.Cos(radians) - (y - centerY) * Math.Sin(radians) + centerX;
                    double newY = (x - centerX) * Math.Sin(radians) + (y - centerY) * Math.Cos(radians) + centerY;

                    // Convertir les coordonnées en entiers pour accéder à la matrice
                    int roundX = (int)Math.Round(newX);
                    int roundY = (int)Math.Round(newY);

                    // Vérifier si les nouvelles coordonnées sont à l'intérieur de l'image
                    if (roundX >= 0 && roundX < largeur && roundY >= 0 && roundY < hauteur)
                    {
                        // Copier le pixel de l'image d'origine vers l'image tournée
                        rotatedMat[x, y] = mat[roundX, roundY];
                    }
                    else
                    {
                        // Si les coordonnées sont en dehors de l'image, mettre un pixel noir
                        rotatedMat[x, y] = new Pixel(0, 0, 0);
                    }
                }
            }

            // Mettre à jour la matrice de pixels avec l'image tournée
            mat = rotatedMat;
        }


        public void Rotate90DegreesClockwise()
        {
            // Création d'une nouvelle matrice pour stocker l'image rotée
            Pixel[,] rotatedImage = new Pixel[hauteur, largeur];

            // Parcours de la matrice d'origine pour remplir la matrice rotée
            for (int i = 0; i < largeur; i++)
            {
                for (int j = 0; j < hauteur; j++)
                {
                    // Calcul des nouvelles coordonnées pour la rotation de 90 degrés
                    int newI = j;
                    int newJ = largeur - i - 1;

                    // Copie du pixel de l'image d'origine vers la nouvelle position dans l'image rotée
                    rotatedImage[newI, newJ] = mat[i, j];
                }
            }

            // Mise à jour de la matrice de l'image avec l'image rotée
            mat = rotatedImage;

            // Mise à jour de la taille de l'image après rotation
            int temp = largeur;
            largeur  = hauteur;
            hauteur = temp;
        }
        public void Embossing()
        {
            // Définir le filtre d'embossage
            int[,] embossFilter = {
            { -2, -1, 0 },
            { -1, 1, 1 },
            { 0, 1, 2 } };

            // Créer une copie de l'image originale pour stocker l'image embossée
            Pixel[,] embossedImage = new Pixel[largeur, hauteur];
            // Parcourir chaque pixel de l'image
            for (int i = 0; i < largeur; i++)
            {
                for (int j = 0; j < hauteur; j++)
                {
                    int sumR = 0, sumG = 0, sumB = 0;
                    // Appliquer le filtre d'embossage à chaque pixel et ses voisins
                    for (int k = -1; k <= 1; k++)
                    {
                        for (int l = -1; l <= 1; l++)
                        {
                            int neighborI = i + k;
                            int neighborJ = j + l;

                            if (neighborI >= 0 && neighborI < largeur && neighborJ >= 0 && neighborJ < hauteur)
                            {
                                // Calculer la somme pondérée des canaux de couleur
                                sumR += mat[neighborI, neighborJ].R * embossFilter[k + 1, l + 1];
                                sumG += mat[neighborI, neighborJ].G * embossFilter[k + 1, l + 1];
                                sumB += mat[neighborI, neighborJ].B * embossFilter[k + 1, l + 1];
                            }
                        }
                    }

                    // Limiter les valeurs à la plage [0, 255]
                    sumR = Math.Max(0, Math.Min(255, sumR));
                    sumG = Math.Max(0, Math.Min(255, sumG));
                    sumB = Math.Max(0, Math.Min(255, sumB));

                    // Affecter les nouvelles valeurs aux pixels de l'image embossée
                    embossedImage[i, j] = new Pixel((byte)sumR, (byte)sumG, (byte)sumB);
                }
            }
            // Remplacer l'image d'origine par l'image embossée
            mat = embossedImage;
        }
        public void RenforcerBords()
        {
            // Définir les filtres de Sobel pour la détection des bords en direction horizontale et verticale
            int[,] sobelHorizontal = {
        { -1, 0, 1 },
        { -2, 0, 2 },
        { -1, 0, 1 }
    };

            int[,] sobelVertical = {
        { -1, -2, -1 },
        { 0, 0, 0 },
        { 1, 2, 1 }
    };

            // Créer une copie de l'image originale pour stocker l'image avec les bords renforcés
            Pixel[,] edgeEnhancedImage = new Pixel[largeur, hauteur];

            // Parcourir chaque pixel de l'image
            for (int i = 0; i < largeur; i++)
            {
                for (int j = 0; j < hauteur; j++)
                {
                    int sumRHorizontal = 0, sumGHorizontal = 0, sumBHorizontal = 0;
                    int sumRVertical = 0, sumGVertical = 0, sumBVertical = 0;

                    // Appliquer les filtres de Sobel pour la détection des bords en direction horizontale et verticale
                    for (int k = -1; k <= 1; k++)
                    {
                        for (int l = -1; l <= 1; l++)
                        {
                            int neighborI = i + k;
                            int neighborJ = j + l;

                            if (neighborI >= 0 && neighborI < largeur && neighborJ >= 0 && neighborJ < hauteur)
                            {
                                // Calculer la somme pondérée des canaux de couleur pour chaque filtre de Sobel
                                sumRHorizontal += mat[neighborI, neighborJ].R * sobelHorizontal[k + 1, l + 1];
                                sumGHorizontal += mat[neighborI, neighborJ].G * sobelHorizontal[k + 1, l + 1];
                                sumBHorizontal += mat[neighborI, neighborJ].B * sobelHorizontal[k + 1, l + 1];

                                sumRVertical += mat[neighborI, neighborJ].R * sobelVertical[k + 1, l + 1];
                                sumGVertical += mat[neighborI, neighborJ].G * sobelVertical[k + 1, l + 1];
                                sumBVertical += mat[neighborI, neighborJ].B * sobelVertical[k + 1, l + 1];
                            }
                        }
                    }

                    // Calculer le gradient de couleur total pour renforcer les bords
                    int sumR = Math.Min(255, (int)Math.Sqrt(sumRHorizontal * sumRHorizontal + sumRVertical * sumRVertical));
                    int sumG = Math.Min(255, (int)Math.Sqrt(sumGHorizontal * sumGHorizontal + sumGVertical * sumGVertical));
                    int sumB = Math.Min(255, (int)Math.Sqrt(sumBHorizontal * sumBHorizontal + sumBVertical * sumBVertical));

                    // Affecter les nouvelles valeurs aux pixels de l'image avec les bords renforcés
                    edgeEnhancedImage[i, j] = new Pixel((byte)sumR, (byte)sumG, (byte)sumB);
                }
            }

            // Remplacer l'image d'origine par l'image avec les bords renforcés
            mat = edgeEnhancedImage;
        }
        public void AppliquerFlouImportant()
        {
            Pixel[,] imageFloue = new Pixel[largeur, hauteur];

            for (int y = 0; y < hauteur; y++)
            {
                for (int x = 0; x < largeur; x++)
                {
                    int totalR = 0;
                    int totalG = 0;
                    int totalB = 0;
                    int count = 0;

                    // Parcourir un voisinage plus grand (5x5) autour du pixel (x, y) pour calculer la moyenne
                    for (int j = -2; j <= 2; j++)
                    {
                        for (int i = -2; i <= 2; i++)
                        {
                            int newX = x + i;
                            int newY = y + j;

                            // Vérifier que les indices restent dans les limites de l'image
                            if (newX >= 0 && newX < largeur& newY >= 0 && newY < hauteur)
                            {
                                totalR += mat[newX, newY].R;
                                totalG += mat[newX, newY].G;
                                totalB += mat[newX, newY].B;
                                count++;
                            }
                        }
                    }

                    // Calculer la moyenne des valeurs de couleur
                    int avgR = totalR / count;
                    int avgG = totalG / count;
                    int avgB = totalB / count;

                    // Mettre à jour le pixel de l'image floue avec la moyenne calculée
                    imageFloue[x, y] = new Pixel((byte)avgR, (byte)avgG, (byte)avgB);
                }
            }

            // Remplacer l'image originale par l'image floue
            mat = imageFloue;
        }
        public void ResizeImage(double scaleFactor)
        {
            // Calculer les nouvelles dimensions de l'image
            int newWidth = (int)Math.Round(largeur * scaleFactor);
            int newHeight = (int)Math.Round(hauteur * scaleFactor);

            // Créer une nouvelle matrice pour l'image agrandie
            Pixel[,] resizedImage = new Pixel[newWidth, newHeight];

            // Parcourir chaque pixel de la nouvelle image agrandie
            for (int y = 0; y < newHeight; y++)
            {
                for (int x = 0; x < newWidth; x++)
                {
                    // Coordonnées correspondantes dans l'image d'origine
                    int originalX = (int)Math.Round(x / scaleFactor);
                    int originalY = (int)Math.Round(y / scaleFactor);

                    // Vérifier les limites pour ne pas sortir de l'image d'origine
                    if (originalX >= 0 && originalX < largeur && originalY >= 0 && originalY < hauteur)
                    {
                        // Copier le pixel de l'image d'origine vers la nouvelle image agrandie
                        resizedImage[x, y] = mat[originalX, originalY];
                    }
                    else
                    {
                        // Si les coordonnées sont en dehors des limites, remplir avec un pixel noir
                        resizedImage[x, y] = new Pixel(0, 0, 0);
                    }
                }
            }

            // Mettre à jour les dimensions de l'image et la matrice
            largeur = newWidth;
            hauteur = newHeight;
            mat = resizedImage;
        }
        public void DetectEdges()
        {
            // Création des masques Sobel
            int[,] sobelX = { { -1, 0, 1 }, { -2, 0, 2 }, { -1, 0, 1 } };
            int[,] sobelY = { { -1, -2, -1 }, { 0, 0, 0 }, { 1, 2, 1 } };

            // Création de la matrice pour stocker les résultats
            int[,] edgeMatrix = new int[largeur, hauteur];

            // Parcours de chaque pixel de l'image (sauf les bords)
            for (int i = 1; i < largeur - 1; i++)
            {
                for (int j = 1; j < hauteur - 1; j++)
                {
                    // Calcul du gradient horizontal
                    int gradientX = 0;
                    for (int m = -1; m <= 1; m++)
                    {
                        for (int n = -1; n <= 1; n++)
                        {
                            gradientX += mat[i + m, j + n].R * sobelX[m + 1, n + 1];
                        }
                    }

                    // Calcul du gradient vertical
                    int gradientY = 0;
                    for (int m = -1; m <= 1; m++)
                    {
                        for (int n = -1; n <= 1; n++)
                        {
                            gradientY += mat[i + m, j + n].R * sobelY[m + 1, n + 1];
                        }
                    }

                    // Calcul de la magnitude du gradient
                    int magnitude = (int)Math.Sqrt(gradientX * gradientX + gradientY * gradientY);

                    // Limiter la magnitude à 255
                    magnitude = Math.Min(255, magnitude);

                    // Affecter la magnitude au pixel
                    edgeMatrix[i, j] = magnitude;
                }
            }

            // Remplacer les valeurs des pixels par les valeurs de la matrice de bord
            for (int i = 0; i < largeur; i++)
            {
                for (int j = 0; j < hauteur; j++)
                {
                    byte val = (byte)edgeMatrix[i, j];
                    mat[i, j].R = val;
                    mat[i, j].G = val;
                    mat[i, j].B = val;
                }
            }
        }
        


    }
}
