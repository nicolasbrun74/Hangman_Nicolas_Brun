using System.IO;
using System.Security.Policy;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;


namespace hangman_Nicolas_Brun
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        //<!--**************************************** Zone variables *****************************************************-->

        private Random random = new Random();
        MediaPlayer playMedia = new MediaPlayer();

        private DispatcherTimer timer;
        private int tempsRestant = 60;

        // Mot à deviner
        private string motADeviner;

        // AJOUT : Mot affiché avec des tirets
        private string motCache;

        private bool partieTerminee = false;


        // Nombre d'erreurs autorisées
        private int erreurs = 0;

        // Nombre maximum d'erreurs
        private int erreursMax = 6;

        // Lettres déjà utilisées
        private string lettresUtilisees = "";

        // Tableau des thèmes et des mots
        private List<string> mots = new List<string>();

        //<!--**************************************** Fin Zone variables *****************************************************-->


        //<!--**************************************** Zone constructeur *****************************************************-->

        public MainWindow()
        {
            InitializeComponent();

            ChargerMots();

            var uri = new Uri(@"Musique/Jungle_music.mp3", UriKind.Relative);

            playMedia.Open(uri);
            playMedia.Play();

            // Initialisation du chronomètre
            timer = new DispatcherTimer();
            timer.Interval = new TimeSpan(0, 0, 1);
            timer.Tick += new EventHandler(timer_tick);

            NouveauMot();
        }

        //<!--**************************************** Fin Zone constructeur *****************************************************-->

        //<!--**************************************** Zone Chargement des mots *****************************************************-->

        private void ChargerMots()
        {
            using (var MyFile = File.OpenText(@"Ressource/mot_pendu.txt"))
            {
                string TxtContent = null;

                do
                {
                    TxtContent = MyFile.ReadLine();

                    if (TxtContent != null && TxtContent != "")
                    {
                        mots.Add(TxtContent);
                    }

                } while (TxtContent != null);
            }
        }

        //<!--**************************************** Fin Zone Chargement des mots *****************************************************-->

        //<!--**************************************** Zone Chronomètre *****************************************************-->

        private void timer_tick(object sender, EventArgs e)
        {
            tempsRestant--;

            txtTimer.Text = "Temps : " + tempsRestant + " s";

            if (tempsRestant <= 0)
            {
                timer.Stop();
                partieTerminee = true;

                MessageBox.Show("Temps écoulé ! Tu as perdu !");
            }
        }

        //<!--**************************************** Fin Zone Chronomètre *****************************************************-->

        private void NouveauMot()
{
            // Choisir un nouveau mot au hasard
            int index = random.Next(mots.Count);
            motADeviner = mots[index];

    // Cacher les lettres
    motCache = "";

    for (int i = 0; i < motADeviner.Length; i++)
    {
        motCache = motCache + "_ ";
    }

    // Réinitialiser les erreurs
    erreurs = 0;

    // Réinitialiser les lettres utilisées
    lettresUtilisees = "";

    // Réinitialiser la partie
    partieTerminee = false;

    // Réinitialiser les boutons
    ReinitialiserBoutons();

    // Afficher le mot caché
    txtMot.Text = motCache;

    // Afficher le pendu
    AfficherPendu();

            tempsRestant = 60;
            txtTimer.Text = "Temps : " + tempsRestant + " s";

            timer.Stop();
            timer.Start();
        }

        private void ReinitialiserBoutons()
        {
            bouton_a.IsEnabled = true;
            bouton_b.IsEnabled = true;
            bouton_c.IsEnabled = true;
            bouton_d.IsEnabled = true;
            bouton_e.IsEnabled = true;
            bouton_f.IsEnabled = true;
            bouton_g.IsEnabled = true;
            bouton_h.IsEnabled = true;
            bouton_i.IsEnabled = true;
            bouton_j.IsEnabled = true;
            bouton_k.IsEnabled = true;
            bouton_l.IsEnabled = true;
            bouton_m.IsEnabled = true;
            bouton_n.IsEnabled = true;
            bouton_o.IsEnabled = true;
            bouton_p.IsEnabled = true;
            bouton_q.IsEnabled = true;
            bouton_r.IsEnabled = true;
            bouton_s.IsEnabled = true;
            bouton_t.IsEnabled = true;
            bouton_u.IsEnabled = true;
            bouton_v.IsEnabled = true;
            bouton_w.IsEnabled = true;
            bouton_x.IsEnabled = true;
            bouton_y.IsEnabled = true;
            bouton_z.IsEnabled = true;

            bouton_a.ClearValue(Button.BackgroundProperty);
            bouton_b.ClearValue(Button.BackgroundProperty);
            bouton_c.ClearValue(Button.BackgroundProperty);
            bouton_d.ClearValue(Button.BackgroundProperty);
            bouton_e.ClearValue(Button.BackgroundProperty);
            bouton_f.ClearValue(Button.BackgroundProperty);
            bouton_g.ClearValue(Button.BackgroundProperty);
            bouton_h.ClearValue(Button.BackgroundProperty);
            bouton_i.ClearValue(Button.BackgroundProperty);
            bouton_j.ClearValue(Button.BackgroundProperty);
            bouton_k.ClearValue(Button.BackgroundProperty);
            bouton_l.ClearValue(Button.BackgroundProperty);
            bouton_m.ClearValue(Button.BackgroundProperty);
            bouton_n.ClearValue(Button.BackgroundProperty);
            bouton_o.ClearValue(Button.BackgroundProperty);
            bouton_p.ClearValue(Button.BackgroundProperty);
            bouton_q.ClearValue(Button.BackgroundProperty);
            bouton_r.ClearValue(Button.BackgroundProperty);
            bouton_s.ClearValue(Button.BackgroundProperty);
            bouton_t.ClearValue(Button.BackgroundProperty);
            bouton_u.ClearValue(Button.BackgroundProperty);
            bouton_v.ClearValue(Button.BackgroundProperty);
            bouton_w.ClearValue(Button.BackgroundProperty);
            bouton_x.ClearValue(Button.BackgroundProperty);
            bouton_y.ClearValue(Button.BackgroundProperty);
            bouton_z.ClearValue(Button.BackgroundProperty);
        }

        private void VerifierLettre(char lettre, Button bouton)
        {
            if (partieTerminee)
            {
                return;
            }

            if (lettresUtilisees.Contains(lettre))
            {
                return;
            }

            lettresUtilisees = lettresUtilisees + lettre;

            // Désactiver le bouton
            bouton.IsEnabled = false;

            if (motADeviner.Contains(lettre))
            {
                // Bonne lettre : bouton vert
                bouton.Background = Brushes.LightGreen;

                char[] caracteres = motADeviner.ToCharArray();

                for (int i = 0; i < motADeviner.Length; i++)
                {
                    if (motADeviner[i] == lettre)
                    {
                        caracteres[i] = lettre;
                    }
                    else
                    {
                        caracteres[i] = motCache[i * 2];
                    }
                }

                motCache = "";

                for (int i = 0; i < caracteres.Length; i++)
                {
                    motCache = motCache + caracteres[i] + " ";
                }

                txtMot.Text = motCache;

                if (!motCache.Contains('_'))
                {
                    partieTerminee = true;
                    MessageBox.Show("Bravo ! Tu as gagné !");
                }
            }
            else
            {
                // Mauvaise lettre : bouton rouge
                bouton.Background = Brushes.LightCoral;

                erreurs++;

                AfficherPendu();

                if (erreurs >= erreursMax)
                {
                    partieTerminee = true;
                    MessageBox.Show("Perdu ! Le mot était : " + motADeviner);
                }
            }
        }

        private void AfficherPendu()
        {
            // Toutes les images du pendu
            Image[] images =
            {
        Img_Pendu1,
        Img_Pendu2,
        Img_Pendu3,
        Img_Pendu4,
        Img_Pendu5,
        Img_Pendu6,
        Img_Pendu7
    };

            // Cacher toutes les images sauf celle correspondant aux erreurs
            for (int i = 0; i < images.Length; i++)
            {
                if (i == erreurs)
                {
                    images[i].Visibility = Visibility.Visible;
                }
                else
                {
                    images[i].Visibility = Visibility.Collapsed;
                }
            }
        }

        private void bouton_a_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('a', (Button)sender);

        }

        private void bouton_b_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('b', (Button)sender);

        }

        private void bouton_c_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('c', (Button)sender);

        }

        private void bouton_d_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('d', (Button)sender);

        }

        private void bouton_e_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('e', (Button)sender);

        }

        private void bouton_f_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('f', (Button)sender);

        }

        private void bouton_g_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('g', (Button)sender);

        }

        private void bouton_h_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('h', (Button)sender);

        }

        private void bouton_i_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('i', (Button)sender);

        }

        private void bouton_j_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('j', (Button)sender);

        }

        private void bouton_k_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('k', (Button)sender);

        }

        private void bouton_l_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('l', (Button)sender);

        }

        private void bouton_m_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('m', (Button)sender);

        }

        private void bouton_n_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('n', (Button)sender);

        }

        private void bouton_o_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('o', (Button)sender);

        }

        private void bouton_p_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('p', (Button)sender);

        }

        private void bouton_q_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('q', (Button)sender);

        }

        private void bouton_r_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('r', (Button)sender);

        }

        private void bouton_s_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('s', (Button)sender);

        }

        private void bouton_t_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('t', (Button)sender);

        }

        private void bouton_u_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('u', (Button)sender);

        }

        private void bouton_v_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('v', (Button)sender);

        }

        private void bouton_w_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('w', (Button)sender);

        }

        private void bouton_x_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('x', (Button)sender);

        }

        private void bouton_y_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('y', (Button)sender);

        }

        private void bouton_z_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('z', (Button)sender);

        }

        private void bouton_nouveauMot_click(object sender, RoutedEventArgs e)
        {
            NouveauMot();

        }
    }
}