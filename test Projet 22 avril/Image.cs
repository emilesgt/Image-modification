using System;
using System.Diagnostics;
using System.IO;

namespace test_Projet_22_avril
{
    public class Image
    {
        /// <summary>
        /// Création des attributs
        /// </summary>
        private Pixel[,] mat;
        private string type;
        private int nombreBytes;
        private int TailleHeaderinfo;
        public int largeur;
        public int hauteur;

        /// <summary>
        /// Constructeur 1. TOut d'abord, l'en-tête est rempli, puis la matrice de pixels, en innitialisant une matrice nulle.
        /// </summary>
        /// <param name="chemin"> Lien vers le fichier en question (photo) </param>
        public Image(string chemin)
        {
            byte[] tableau = File.ReadAllBytes(chemin);
            int[] tab0 = { tableau[2], tableau[3], tableau[4], tableau[5] };

            type = Convert.ToString(Convert.ToChar(tableau[0])) + Convert.ToString(Convert.ToChar(tableau[1]));
            int[] tab1 = { tableau[10], tableau[11], tableau[12], tableau[13] };
            TailleHeaderinfo = Convertir_Endian_To_Int(tab1);
            int[] tab2 = {tableau[18], tableau[19], tableau[20], tableau[21] };
            largeur = Convertir_Endian_To_Int(tab2);
            int[] tab3 = {tableau[22], tableau[23], tableau[24], tableau[25] };
            hauteur = Convertir_Endian_To_Int(tab3);

            int nbEnI = 0;
            int nbEnJ = 0;
            nbEnI = largeur %  4;
            nbEnJ = hauteur %  4;
            Pixel[,] matriceNoire = new Pixel[largeur + nbEnI, hauteur + nbEnJ];
            for (int i = 0; i < largeur; i++)
            {
                for (int j = 0; j < hauteur; j++)
                {
                    matriceNoire[i, j] = new Pixel(0, 0, 0);
                }
            }
            nombreBytes = Convertir_Endian_To_Int(tab0) + 3 * nbEnI + 3 * nbEnJ;

            int a = TailleHeaderinfo;
            for (int i = 0; i < matriceNoire.GetLength(1); i++)
            {
                for (int j = 0; j < matriceNoire.GetLength(0); j++)
                {
                    if (!(j >= largeur || i >= hauteur))
                    {
                         matriceNoire[j, i] = new Pixel(tableau[a + 2], tableau[a + 1], tableau[a]);
                         a = a + 3;
                    }
                }
            }
            largeur = matriceNoire.GetLength(0);
            hauteur = matriceNoire.GetLength(1);
            mat = matriceNoire;
        }

        /// <summary>
        /// Second constructeur : avec la taille de la matrice.
        /// </summary>
        /// <param name="largeur"> nombre de lignes </param>
        /// <param name="hauteur"> nombre de colonnes </param>
        public Image(int largeur, int hauteur)
        {
            this.largeur = largeur;
            this.hauteur = hauteur;
            mat = new Pixel[largeur, hauteur];
        }

        /// <summary>
        /// Accéder à la matrice de pixels
        /// </summary>
        public Pixel[,] Mat
        {
            get { return mat; }
        }

        /// <summary>
        /// Retourne l'image, à la manière d'un miroir. 
        /// On crée un pixel temporaire, pour inverser les deux pixels de l'image symétriquement par rapport à la verticale au centre de l'image.
        /// p
        /// </summary>
        public void Miroir()
        {
            for (int i = 0; i < largeur / 2; i++)
            {
                for (int j = 0; j < hauteur; j++)
                {
                    Pixel temporaire = new Pixel(0, 0, 0);
                    temporaire.Clonage(mat[largeur - i - 1, j]);
                    mat[largeur - i - 1, j].Clonage(mat[i, j]);
                    mat[i, j].Clonage(temporaire);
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

        
        /// <summary>
        ///  Ici, on prend chaque pixel de la matrice, et on fait la moyenne de son rouge, son vert et son bleu, que l'on remplace dans sa valeur de rouge, de vert et de bleu finale.
        ///  Ainsi, chaque pixel est défini par une meme valeur pour son rouge, son vert et son bleu, soit des nuances de gris.
        /// </summary>
        public void Nuances_de_gris()
        {
            for (int i = 0; i < largeur; i++)
            {
                for (int j = 0; j < hauteur; j++)
                {
                    int moy = (mat[i, j].B + mat[i, j].G + mat[i, j].R) / 3;
                    mat[i, j].B = (byte) moy;
                    mat[i, j].G = (byte) moy;
                    mat[i, j].R = (byte) moy;
                }
            }
        }


        /// <summary>
        /// Effectue la conversion d'un endian à un entier.
        /// </summary>
        /// <param name="tab"></param>
        /// <returns> retourne l'endian converti en entier. </returns>
        public int Convertir_Endian_To_Int(int[] tab)
        {
            int retour = 0;
            for (int i = tab.Length - 1; i >= 0; i--)
            {
                retour += Convert.ToInt32(Math.Pow(256, i) * tab[i]);
            }
            return retour;
        }
        /// <summary>
        /// Effectue la conversion d'un entier à un endian.
        /// </summary>
        /// <param name="valeur"></param>
        /// <returns> retourne l'entier converti. </returns>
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

        /// <summary>
        /// Fait l'opération inverse: remplie d'abord le tableau avec l'en-tête du fichier, puis place les composantes de la matrice de pixel dedans.
        /// Au final, cette fonction effectue une conversion d'une représentation matricielle des pixels d'une image en un tableau d'octets conforme au format BMP.
        /// </summary>
        /// <returns></returns>
        public byte[] From_Image_To_File()
        {
            byte[] retour = new byte[TailleHeaderinfo + largeur * hauteur * 3];
            retour[0] = 66;
            retour[1] = 77;
            byte[] TabTailleFichier = Convertir_Int_To_Endian(nombreBytes);
            byte[] TabTailleHeader = Convertir_Int_To_Endian(TailleHeaderinfo);
            byte[] TabTailleHeader2 = Convertir_Int_To_Endian(TailleHeaderinfo - 14);
            byte[] longueurTab = Convertir_Int_To_Endian(largeur);
            byte[] hauteurTab = Convertir_Int_To_Endian(hauteur);
            byte[] TailleImage = Convertir_Int_To_Endian(largeur * hauteur * 3);
            for (int i = 0; i < TabTailleFichier.Length; i++)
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
                        // Gérer le dépassement de tableau (facultatif)
                        // Vous pouvez choisir de sortir de la boucle ou de prendre d'autres mesures nécessaires.
                        // break; // Pour sortir de la boucle
                        // return null; // Pour retourner null
                    }
                }
            }
            return retour;
        }

        /// <summary>
        /// Tout d'abord, on convertit l'angle choisi en radians. On va ensuite partir du centre de l'image, puis on va appliquer la matrice de rotation.
        /// Les coordonnées du pixel sont déterminées par X et Y (i et j pour les boucles). En X, on applique le cosinus de l'angle en radian, moins le sinus de l'angle.
        /// Pour Y, on applque le sinus de l'angle plus le cosinus dde l'angle. Tous multipliés par leur coordonnée moins les coordonnées du centre, pour les remplacer dans la nouvelle matrice. 
        /// </summary>
        /// <param name="angle"></param>
        public void RotationDeLimage(double angle)
        {
            double AngleEnRadians = angle * Math.PI / 180.0;

            double centreEnX = largeur / 2.0;
            double centreEnY = hauteur / 2.0;


            Pixel[,] matriceTournée = new Pixel[largeur, hauteur];

            for (int i = 0; i < largeur; i++)
            {
                for (int j = 0; j < hauteur; j++)
                {
                    double nouvellePositionX = (i-centreEnX)* Math.Cos( AngleEnRadians )-(j-centreEnY)* Math.Sin( AngleEnRadians ) + centreEnX;
                   
                    double nouvellePositionY = (i-centreEnX)* Math.Sin( AngleEnRadians )+(j-centreEnY)* Math.Cos( AngleEnRadians ) + centreEnY;

                    int conversionX = (int) Math.Round(nouvellePositionX);

                    int conversionY = (int) Math.Round(nouvellePositionY);

                    if (conversionX >= 0 && conversionX < largeur && conversionY >= 0 && conversionY < hauteur)
                    {
                         matriceTournée[i, j] = mat[conversionX, conversionY];
                    }
                    else
                    {   
                         matriceTournée[i, j] = new Pixel(0, 0, 0);
                    }
                }
            }
            mat = matriceTournée;
        }
        
        /// <summary>
        /// On va utiliser une matrice de convolution. On va parcourir tous les pixels de l'image. On va applliquer la matrice à ses voisins: 
        /// pour chacun de ces pixels, on aditionne le produit de chacun de ses voisins avec la case de la matrice correspondante. Le nouveau pixel est alors cette somme. 
        /// On effectue cela pour le rouge, le vert et le bleu de chaque pixel.
        /// </summary>
        public void Repoussage()
        {
            int[,] matConvolution = 
                {
                    {-2, -1, 0},
                    { -1, 1, 1},
                    { 0, 1, 2}
                };

            
            Pixel[,] imageRepoussee= new Pixel[largeur, hauteur];
            for (int i = 0; i < largeur; i++)
            {
                for (int j = 0; j < hauteur; j++)
                {
                    int sommeRouge = 0, sommeVert = 0, sommeBleu= 0;

                   
                    for (int x = -1; x <= 1; x++)
                    {
                        for (int y = -1; y <= 1; y++)
                        {
                            int voisinI = i + x;
                            int voisinJ = j + y;

                            if (voisinI >= 0 && voisinI < largeur && voisinJ >= 0 && voisinJ < hauteur)
                            {
                                sommeRouge += mat[voisinI, voisinJ].R * matConvolution[x + 1, y + 1];
                                sommeVert += mat[voisinI, voisinJ].G * matConvolution[x + 1, y + 1];
                                sommeBleu += mat[voisinI, voisinJ].B * matConvolution[x + 1, y + 1];
                            }
                        }
                    }
                    sommeRouge = Math.Max(0, Math.Min(255, sommeRouge));
                    sommeVert = Math.Max(0, Math.Min(255, sommeVert));
                    sommeBleu = Math.Max(0, Math.Min(255, sommeBleu));

                    imageRepoussee[i, j] = new Pixel((byte) sommeRouge, (byte) sommeVert, (byte) sommeBleu);
                }
            }
            mat = imageRepoussee;
        }

        /// <summary>
        /// On va utiliser une matrice de convolution. On va parcourir tous les pixels de l'image. On va applliquer la matrice à ses voisins: 
        /// pour chacun de ces pixels, on aditionne le produit de chacun de ses voisins avec la case de la matrice correspondante. Le nouveau pixel est alors cette somme. 
        /// On effectue cela pour le rouge, le vert et le bleu de chaque pixel.
        /// </summary>
        public void RenforcerBords()
        {
            int[,] matriceConvolutionHoriz = 
                {
                    { -1,0, 1 },
                    { -2,0, 2 },
                    { -1, 0,1  }
                };

            int[,] matriceConvolutionVert = 
                {
                    { -1, -2, -1 },
                    {  0,  0,  0 },
                     {  1,  2,  1 }
                };

            Pixel[,] imageBordsRenforces = new Pixel[largeur, hauteur];

            for (int x = 0; x < largeur; x++)
            {
                for (int y = 0; y < hauteur; y++)
                {
                    int sommeRougeHoriz = 0, sommeVertHoriz = 0, sommeBleuHoriz = 0;
                    int sommeRougeVert = 0, sommeVertVert = 0, sommeBleuVert = 0;

                    for (int i = -1; i <= 1; i++)
                    {
                        for (int j = -1; j <= 1; j++)
                        {
                            int voisinEnX = x + i;
                            int voisinEnY = y + j;

                            if (voisinEnX >= 0 && voisinEnX < largeur && voisinEnY >= 0 && voisinEnY < hauteur)
                            {
                                sommeRougeHoriz+= mat[voisinEnX , voisinEnY].R * matriceConvolutionHoriz [i +1, j + 1];
                                sommeVertHoriz+= mat[ voisinEnX, voisinEnY].G *  matriceConvolutionHoriz [i +1, j + 1];
                                sommeBleuHoriz+= mat[voisinEnX, voisinEnY].B * matriceConvolutionHoriz[i + 1, j + 1];

                                sommeRougeVert+= mat[ voisinEnX, voisinEnY].R  * matriceConvolutionVert[i+ 1,j + 1];
                                sommeVertVert+= mat[voisinEnX, voisinEnY].G  * matriceConvolutionVert[i + 1, j + 1];
                                sommeBleuVert +=  mat[voisinEnX , voisinEnY].B * matriceConvolutionVert[i + 1, j + 1];
                            }
                        }
                    }
                    //Ici, on vérifie que la somme ne dépasse pas 255. SInon, problème...
                    int sommeRouge = Math.Min(255, (int)Math.Sqrt(sommeRougeHoriz * sommeRougeHoriz + sommeRougeVert * sommeRougeVert));
                    int sommeVert = Math.Min(255, (int)Math.Sqrt(sommeVertHoriz * sommeVertHoriz + sommeVertVert * sommeVertVert));
                    int sommeBleu = Math.Min(255, (int)Math.Sqrt(sommeBleuHoriz * sommeBleuHoriz + sommeBleuVert * sommeBleuVert));

                        imageBordsRenforces[x, y] = new Pixel((byte) sommeRouge, (byte) sommeVert,(byte) sommeBleu);
                }
            }

            mat = imageBordsRenforces;
        }


        /// <summary>
        /// Ici en revanche nous n'utilisons pas de matrice de convolution, mais effectuons simplement la moyenne des pixels voisins a chaque pixel.
        /// Les valeurs des nouveaux pixels seront donc plus rapporhcées, ce qui représentera un flou. On utilise les voisins dans un rayon de 2 cases, soit 25 pixels aux alentours.
        /// </summary>
        public void AppliquerFlou()
        {
            Pixel[,] imageFloue = new Pixel [largeur, hauteur];

            for (int y = 0; y <hauteur; y++)
             {
                for ( int x = 0; x < largeur; x++)
                {
                    int sommeTotaleRouge= 0;
                    int sommeTotaleVert= 0;
                    int sommeTotaleBleu =  0;
                    int nombreDePixels =0;

                    for (int  j= -2;j <= 2; j++)
                    {
                        for (int i = -2; i<= 2; i++)
                        {
                            int nouvelX= x + i;
                            int nouvelY= y + j;

                            if (nouvelX>= 0 && nouvelX< largeur && nouvelY>= 0 && nouvelY< hauteur)
                            {
                                sommeTotaleRouge+= mat[nouvelX,nouvelY].R;
                                sommeTotaleVert+= mat[nouvelX,nouvelY].G;
                                sommeTotaleBleu+= mat[nouvelX,nouvelY].B;
                                nombreDePixels ++;
                            }
                        }
                    }

                    int moyenneRouge= sommeTotaleRouge /  nombreDePixels;
                    int moyenneVert= sommeTotaleVert /  nombreDePixels ;
                    int moyenneBleu= sommeTotaleBleu /  nombreDePixels;

                    imageFloue [ x ,y] = new Pixel( (byte) moyenneRouge,(byte) moyenneVert, (byte) moyenneBleu);
                }
            }

            mat = imageFloue;
        }
        /// <summary>
        /// On calcule les nouvelles dimension. On parcourt les pixels de la nouvelle matrice, et on regarde à quoi correspond ce pixel par rapport à la matrice de base,
        /// ramenée à léchelle (en divisant par le coeff). Puis on revoie cette nouvelle matrice.
        /// </summary>
        /// <param name="coeff"></param>
        public void RedimentionnerImage(double coefficient)
        {
            int nouvelleL = (int)Math.Round(largeur * coefficient);
            int nouvelleH = (int)Math.Round(hauteur * coefficient);

            
            Pixel[,] resizedImage = new Pixel[nouvelleL, nouvelleH];

            for (int y = 0; y < nouvelleH; y++)
            {
                for (int x = 0; x < nouvelleL; x++)
                {
                    int originalX = (int)Math.Round(x / coefficient);
                    int originalY = (int)Math.Round(y / coefficient);

                    if (originalX >= 0 && originalX < largeur && originalY >= 0 && originalY < hauteur)
                    {
                        resizedImage[x, y] = mat[originalX, originalY];
                    }
                    else
                    {
                        resizedImage[x, y] = new Pixel(0, 0, 0);
                    }
                }
            }

            largeur = nouvelleL;
            hauteur = nouvelleH;
            mat = resizedImage;
        }

        public void DetecterLesContours()
        {
            int[,] matriceConvolutionEnX = 
                {
                    { -1, 0, 1},
                    {-2, 0,2 },
                    {-1,0, 1}
                 };

            int[,] matriceConvolutionEnY = 
                {
                    {-1,-2, -1 },
                    { 0, 0, 0},
                    { 1, 2,1 }
                };

            int[,] matriceBordsDetectes = new int[largeur, hauteur];

            for (int i = 1; i < largeur -1; i++)
            {
                for (int j= 1; j < hauteur -1;j++)
                {
                    int gradientX= 0;
                    for (int m= -1; m <= 1;m++)
                    {
                        for (int n =-1; n <= 1;n++)
                        {
                            gradientX += mat[i + m, j + n].R *matriceConvolutionEnX[m + 1, n + 1];
                        }
                    }

                    int gradientY =0;
                    for (int m = -1;m <= 1;m++)
                    {
                        for (int n = -1; n <= 1;n++)
                        {
                            gradientY += mat[i +m, j +n].R *matriceConvolutionEnY[m+ 1, n +1];
                        }
                    }

                    int magnitude = (int) Math.Sqrt(gradientX* gradientX +gradientY *gradientY);
                    magnitude = Math.Min(255,magnitude);

                    matriceBordsDetectes[i,j] =magnitude;
                }
            }

            for (int i= 0; i< largeur;i++)
            {
                for (int j =0; j< hauteur;j++)
                {
                    byte  valeurFinale=(byte) matriceBordsDetectes [i, j];
                    mat[i,j].R = valeurFinale;
                    mat[i,j].G = valeurFinale ;
                    mat[i, j].B =  valeurFinale;
                }
            }
        }
        public void PixeliserImage(int tailleGroupe)
        {
            Pixel[,] imagePixelisee = new Pixel[largeur, hauteur];

            for (int y = 0; y < hauteur; y += tailleGroupe)
            {
                for (int x = 0; x < largeur; x += tailleGroupe)
                {
                    // Calculer les limites du gros pixel actuel
                    int debutGrosPixelX = x;
                    int finGrosPixelX = Math.Min(x + tailleGroupe, largeur);
                    int debutGrosPixelY = y;
                    int finGrosPixelY = Math.Min(y + tailleGroupe, hauteur);

                    // Calculer la couleur majoritaire dans le gros pixel actuel
                    int sommeRouge = 0, sommeVert = 0, sommeBleu = 0, compteur = 0;

                    for (int j = debutGrosPixelY; j < finGrosPixelY; j++)
                    {
                        for (int i = debutGrosPixelX; i < finGrosPixelX; i++)
                        {
                            sommeRouge += mat[i, j].R;
                            sommeVert += mat[i, j].G;
                            sommeBleu += mat[i, j].B;
                            compteur++;
                        }
                    }

                    byte couleurRouge = (byte)(sommeRouge / compteur);
                    byte couleurVert = (byte)(sommeVert / compteur);
                    byte couleurBleu = (byte)(sommeBleu / compteur);

                    // Remplir le gros pixel avec la couleur majoritaire
                    for (int j = debutGrosPixelY; j < finGrosPixelY; j++)
                    {
                        for (int i = debutGrosPixelX; i < finGrosPixelX; i++)
                        {
                            imagePixelisee[i, j] = new Pixel(couleurRouge, couleurVert, couleurBleu);
                        }
                    }
                }
            }

            mat = imagePixelisee;
        }
        public void NegatifImage()
        {
            for (int y = 0; y < hauteur; y++)
            {
                for (int x = 0; x < largeur; x++)
                {
                    byte negatifR = (byte)(255 - mat[x, y].R);
                    byte negatifG = (byte)(255 - mat[x, y].G);
                    byte negatifB = (byte)(255 - mat[x, y].B);

                    mat[x, y].R = negatifR;
                    mat[x, y].G = negatifG;
                    mat[x, y].B = negatifB;
                }
            }
        }
        public void Puzzle()
        {
            int tailleGroupeX = largeur / 4;
            int tailleGroupeY = hauteur / 4;

            for (int groupeY = 0; groupeY < 4; groupeY++)
            {
                for (int groupeX = 0; groupeX < 4; groupeX++)
                {
                    if ((groupeX + groupeY) % 2 != 0)
                    {
                        for (int y = 0; y < tailleGroupeY; y++)
                        {
                            for (int x = 0; x < tailleGroupeX / 2; x++)
                            {
                                Pixel temp = mat[groupeX * tailleGroupeX + x, groupeY * tailleGroupeY + y];
                                mat[groupeX * tailleGroupeX + x, groupeY * tailleGroupeY + y] = mat[(groupeX + 1) * tailleGroupeX - x - 1, groupeY * tailleGroupeY + y];
                                mat[(groupeX + 1) * tailleGroupeX - x - 1, groupeY * tailleGroupeY + y] = temp;
                            }
                        }
                    }
                }
            }
        }



    }
}
