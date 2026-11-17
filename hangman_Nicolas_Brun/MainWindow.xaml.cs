using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace hangman_Nicolas_Brun
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Random random = new Random();

        // Mot à deviner
        private string motADeviner;

        // AJOUT : Mot affiché avec des tirets
        private string motCache;

        // Nombre d'erreurs autorisées
        private int erreurs = 0;

        // Nombre maximum d'erreurs
        private int erreursMax = 6;

        // Lettres déjà utilisées
        private string lettresUtilisees = "";

        // Tableau des thèmes et des mots
        private string[] mots =
        {
            // SPORT
            "football", "basketball", "tennis", "natation",
            "rugby", "volleyball", "cyclisme", "boxe",
            "handball", "ski",

            // JEUX VIDEO
            "minecraft", "fortnite", "pokemon", "roblox",
            "gta", "zelda", "valorant", "fifa",
            "rocketleague", "overwatch",

            // ANIMAUX
            "elephant", "girafe", "crocodile", "kangourou",
            "dauphin", "tigre", "lion", "perroquet",
            "pingouin", "singe",

            // FOOTBALLEURS
            "messi", "ronaldo", "mbappe", "neymar",
            "zidane", "benzema", "haaland", "griezmann",
            "ronaldinho", "pele",

            // NOURRITURE
            "pizza", "hamburger", "lasagne", "croissant",
            "chocolat", "fromage", "spaghetti", "sandwich",
            "crepe", "glace"
        };

        public MainWindow()
        {
            InitializeComponent();
            NouveauMot();

        }

        private void NouveauMot()
        {
            // Choisir un mot au hasard
            int index = random.Next(mots.Length);
            motADeviner = mots[index];

            // Cacher toutes les lettres
            motCache = string.Join(" ", Enumerable.Repeat("_", motADeviner.Length));

            // Réinitialiser les erreurs
            erreurs = 0;

            // Réinitialiser les lettres utilisées
            lettresUtilisees = "";

            // Afficher le mot caché
            txtMot.Text = motCache;
        }

        private void VerifierLettre(char lettre)
        {
            if (lettresUtilisees.Contains(lettre))
            {
                return;
            }

            lettresUtilisees += lettre;

            if (motADeviner.Contains(lettre))
            {
                char[] caracteres = motCache.Replace(" ", "").ToCharArray();

                for (int i = 0; i < motADeviner.Length; i++)
                {
                    if (motADeviner[i] == lettre)
                    {
                        caracteres[i] = lettre;
                    }
                }

                motCache = string.Join(" ", caracteres);

                txtMot.Text = motCache;

                if (!motCache.Contains('_'))
                {
                    MessageBox.Show("Bravo ! Tu as gagné !");
                }
            }
            else
            {
                erreurs++;

                if (erreurs >= erreursMax)
                {
                    MessageBox.Show("Perdu ! Le mot était : " + motADeviner);
                }
            }
        }



        private void bouton_a_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('a');

        }

        private void bouton_b_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('b');

        }

        private void bouton_c_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('c');

        }

        private void bouton_d_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('d');

        }

        private void bouton_e_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('e');

        }

        private void bouton_f_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('f');

        }

        private void bouton_g_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('g');

        }

        private void bouton_h_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('h');

        }

        private void bouton_i_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('i');

        }

        private void bouton_j_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('j');

        }

        private void bouton_k_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('k');

        }

        private void bouton_l_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('l');

        }

        private void bouton_m_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('m');

        }

        private void bouton_n_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('n');

        }

        private void bouton_o_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('o');

        }

        private void bouton_p_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('p');

        }

        private void bouton_q_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('q');

        }

        private void bouton_r_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('r');

        }

        private void bouton_s_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('s');

        }

        private void bouton_t_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('t');

        }

        private void bouton_u_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('u');

        }

        private void bouton_v_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('v');

        }

        private void bouton_w_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('w');

        }

        private void bouton_x_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('x');

        }

        private void bouton_y_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('y');

        }

        private void bouton_z_Click(object sender, RoutedEventArgs e)
        {
            VerifierLettre('z');

        }

        private void bouton_nouveauMot_click(object sender, RoutedEventArgs e)
        {
            NouveauMot();

        }
    }
}