#nullable enable
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GalacticShrine.Configuration;
using GalacticShrine.Enumerations.Apparence;
using GalacticShrine.Apparence.Fenetres;
using GalacticShrine.Apparence.Themes;
using GalacticShrine.Enumeration;

namespace GalacticShrine.Apparence.Demo {

	/**
	 * <summary>
	 *   [FR] Démonstration de la nouvelle base propre GalacticShrine.Apparence.
	 *   [EN] Demonstration of the new clean GalacticShrine.Apparence base.
	 * </summary>
	 **/
	public sealed class FormulaireDemoApparence : FenetreWinForms {

		private readonly Panel _PanneauContenu;
		private readonly Label _Titre;
		private readonly Label _Description;
		private readonly Label _Etat;
		private readonly RichTextBox _Aide;

		public FormulaireDemoApparence() {
			SuspendLayout();

			Text = "Galactic-Shrine Apparence - Base propre";
			ImageIconeTitre = CreerIconeDemo();

			MoteurApparence.Options.NomDuTheme = "Sombre";
			MoteurApparence.Options.AlignementTitreBarreTitre = Alignement.Centre;
			MoteurApparence.Options.PositionIconeBarreTitre = Cote.Gauche;
			MoteurApparence.Options.PositionBoutonsBarreTitre = Cote.Droite;
			MoteurApparence.RechargerTheme();

			_PanneauContenu = new Panel {
				BackColor = Color.FromArgb(34, 43, 51),
				TabStop = false
			};

			_Titre = new Label {
				AutoSize = false,
				BackColor = Color.Transparent,
				Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point),
				ForeColor = Color.White,
				Text = "Nouvelle base propre : GalacticShrine.Apparence",
				TextAlign = ContentAlignment.MiddleLeft
			};

			_Description = new Label {
				AutoSize = false,
				BackColor = Color.Transparent,
				Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point),
				ForeColor = Color.FromArgb(215, 225, 232),
				Text = "Moteur d’apparence central, rendu WinForms séparé, thèmes chargés depuis Sombre.GsP / Lumineux.GsP.",
				TextAlign = ContentAlignment.MiddleLeft
			};

			_Etat = new Label {
				AutoSize = false,
				BackColor = Color.FromArgb(28, 36, 43),
				Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point),
				ForeColor = Color.White,
				Padding = new Padding(12, 10, 12, 10),
				TextAlign = ContentAlignment.TopLeft
			};

			_Aide = new RichTextBox {
				ReadOnly = true,
				BorderStyle = BorderStyle.None,
				BackColor = Color.FromArgb(25, 32, 39),
				ForeColor = Color.White,
				Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point),
				DetectUrls = false,
				TabStop = false,
				ScrollBars = RichTextBoxScrollBars.Vertical,
				Text = CreerTexteAide()
			};

			_PanneauContenu.Controls.Add(_Titre);
			_PanneauContenu.Controls.Add(_Description);
			_PanneauContenu.Controls.Add(_Etat);
			_PanneauContenu.Controls.Add(_Aide);
			Controls.Add(_PanneauContenu);

			MinimumSize = new Size(820, 520);
			Size = new Size(1100, 760);

			RepositionnerContenu();
			ActualiserEtat();

			ResumeLayout(false);
		}

		protected override void OnResize(EventArgs E) {
			base.OnResize(E);

			if(!ContenuEstInitialise()) {
				return;
			}

			RepositionnerContenu();
		}

		protected override void OnKeyDown(KeyEventArgs E) {
			base.OnKeyDown(E);

			OptionsApparence Options = MoteurApparence.Options;

			switch(E.KeyCode) {
				case Keys.F1:
					MoteurApparence.ChangerTheme("Sombre");
					break;

				case Keys.F2:
					MoteurApparence.ChangerTheme("Lumineux");
					break;

				case Keys.F3:
					Options.TypeBarreTitre = Options.TypeBarreTitre >= 3 ? 1 : Options.TypeBarreTitre + 1;
					MoteurApparence.Actualiser();
					break;

				case Keys.F4:
					Options.CoinsArrondis = !Options.CoinsArrondis;
					MoteurApparence.Actualiser();
					break;

				case Keys.F5:
					Options.AfficherBarreTitre = !Options.AfficherBarreTitre;
					MoteurApparence.Actualiser();
					break;

				case Keys.F6:
					Options.UtiliserGripSombre = !Options.UtiliserGripSombre;
					MoteurApparence.Actualiser();
					break;

				case Keys.F7:
					Options.AfficherTitreBarreTitre = !Options.AfficherTitreBarreTitre;
					MoteurApparence.Actualiser();
					break;

				case Keys.F8:
					Options.AfficherIconeBarreTitre = !Options.AfficherIconeBarreTitre;
					MoteurApparence.Actualiser();
					break;

				case Keys.F9:
					Options.PositionIconeBarreTitre = Options.PositionIconeBarreTitre == Cote.Gauche ? Cote.Droite : Cote.Gauche;
					MoteurApparence.Actualiser();
					break;

				case Keys.F10:
					Options.PositionBoutonsBarreTitre = Options.PositionBoutonsBarreTitre == Cote.Gauche ? Cote.Droite : Cote.Gauche;
					MoteurApparence.Actualiser();
					break;

				case Keys.F11:
					BasculerAgrandissement();
					break;

				case Keys.F12:
					Options.AlignementTitreBarreTitre = Options.AlignementTitreBarreTitre switch {
						Alignement.Gauche => Alignement.Centre,
						Alignement.Centre => Alignement.Droite,
						_ => Alignement.Gauche
					};
					MoteurApparence.Actualiser();
					break;

				case Keys.Escape:
					Close();
					break;
			}

			if(E.KeyCode == Keys.Add || E.KeyCode == Keys.Oemplus) {
				Options.SeuilAlphaCoinsArrondis = Math.Min(255, Options.SeuilAlphaCoinsArrondis + 16);
				MoteurApparence.Actualiser();
			}

			if(E.KeyCode == Keys.Subtract || E.KeyCode == Keys.OemMinus) {
				Options.SeuilAlphaCoinsArrondis = Math.Max(0, Options.SeuilAlphaCoinsArrondis - 16);
				MoteurApparence.Actualiser();
			}

			if(E.Control) {
				switch(E.KeyCode) {
					case Keys.F1:
						Options.AfficherBoutonReduire = !Options.AfficherBoutonReduire;
						MoteurApparence.Actualiser();
						break;

					case Keys.F2:
						Options.AfficherBoutonAgrandirRestaurer = !Options.AfficherBoutonAgrandirRestaurer;
						MoteurApparence.Actualiser();
						break;

					case Keys.F3:
						Options.AfficherBoutonFermer = !Options.AfficherBoutonFermer;
						MoteurApparence.Actualiser();
						break;

					case Keys.F4:
						Options.ActiverBoutonReduire = !Options.ActiverBoutonReduire;
						MoteurApparence.Actualiser();
						break;

					case Keys.F5:
						Options.ActiverBoutonAgrandirRestaurer = !Options.ActiverBoutonAgrandirRestaurer;
						MoteurApparence.Actualiser();
						break;

					case Keys.F6:
						Options.ActiverBoutonFermer = !Options.ActiverBoutonFermer;
						MoteurApparence.Actualiser();
						break;
				}
			}

			ActualiserEtat();
		}

		private bool ContenuEstInitialise() {
			return _PanneauContenu is not null && _Titre is not null && _Description is not null && _Etat is not null && _Aide is not null;
		}

		private void RepositionnerContenu() {
			if(!ContenuEstInitialise()) {
				return;
			}

			int MargeExterne = 34;
			int Haut = MoteurApparence.Options.AfficherBarreTitre ? MoteurApparence.ThemeActuel.HauteurBarreTitre + 24 : 28;
			int Largeur = Math.Max(200, ClientSize.Width - (MargeExterne * 2));
			int Hauteur = Math.Max(220, ClientSize.Height - Haut - 34);

			_PanneauContenu.SetBounds(MargeExterne, Haut, Largeur, Hauteur);

			int MargeInterne = 24;
			int LargeurInterne = Math.Max(120, _PanneauContenu.ClientSize.Width - (MargeInterne * 2));
			int Y = 20;

			_Titre.SetBounds(MargeInterne, Y, LargeurInterne, 34);
			Y = _Titre.Bottom + 2;

			_Description.SetBounds(MargeInterne, Y, LargeurInterne, 26);
			Y = _Description.Bottom + 16;

			_Etat.SetBounds(MargeInterne, Y, LargeurInterne, 168);
			Y = _Etat.Bottom + 18;

			_Aide.SetBounds(MargeInterne, Y, LargeurInterne, Math.Max(120, _PanneauContenu.ClientSize.Height - Y - 22));
		}

		private void ActualiserEtat() {
			if(!ContenuEstInitialise()) {
				return;
			}

			OptionsApparence Options = MoteurApparence.Options;
			RapportThemeApparence Rapport = ValidateurThemeApparence.Analyser(MoteurApparence.ThemeActuel);

			_Etat.Text =
$@"Thème        : {Options.NomDuTheme,-10} | Source : {SourceThemeActuel}
Barre titre  : {Options.AfficherBarreTitre,-5} | Type : {Options.TypeBarreTitre} | Coins : {Options.CoinsArrondis} | Seuil : {Options.SeuilAlphaCoinsArrondis}
Titre        : {Options.AfficherTitreBarreTitre,-5} | Alignement : {Options.AlignementTitreBarreTitre}
Icône        : {Options.AfficherIconeBarreTitre,-5} | Position : {Options.PositionIconeBarreTitre}
Boutons      : {Options.PositionBoutonsBarreTitre,-6} | Visibles : R={Options.AfficherBoutonReduire}, A={Options.AfficherBoutonAgrandirRestaurer}, F={Options.AfficherBoutonFermer}
Actifs       : R={Options.ActiverBoutonReduire}, A={Options.ActiverBoutonAgrandirRestaurer}, F={Options.ActiverBoutonFermer}
Validation   : Valide={Rapport.EstValide}, Erreurs={Rapport.Erreurs.Count}, Avertissements={Rapport.Avertissements.Count}
Métriques    : Barre={MoteurApparence.ThemeActuel.HauteurBarreTitre}px, Bordure={MoteurApparence.ThemeActuel.TailleBordure}px, Fermer={ObtenirMetrique(Rapport, "Fermeture.TailleEtat")}";
		}


		private static string ObtenirMetrique(RapportThemeApparence Rapport, string Cle) {
			return Rapport.Metriques.TryGetValue(Cle, out string? Valeur) ? Valeur : "?";
		}

		private static string CreerTexteAide() {
			return
@"Commandes de démonstration
──────────────────────────

Thèmes et fenêtre
  F1   Appliquer le thème sombre
  F2   Appliquer le thème lumineux
  F3   Changer le type de barre de titre
  F4   Activer / désactiver les coins arrondis
  F5   Afficher / masquer la barre de titre
  F6   Changer le grip clair / sombre
  F11  Agrandir / restaurer la fenêtre
  +    Augmenter le seuil alpha des coins
  -    Diminuer le seuil alpha des coins
  Échap Fermer la démonstration

Titre et icône
  F7   Afficher / masquer le titre
  F8   Afficher / masquer l’icône
  F9   Déplacer l’icône à gauche / droite
  F12  Changer l’alignement du titre

Boutons de fenêtre
  F10       Déplacer les boutons à gauche / droite
  Ctrl+F1   Afficher / masquer réduire
  Ctrl+F2   Afficher / masquer agrandir/restaurer
  Ctrl+F3   Afficher / masquer fermer
  Ctrl+F4   Activer / désactiver réduire
  Ctrl+F5   Activer / désactiver agrandir/restaurer
  Ctrl+F6   Activer / désactiver fermer";
		}

		private static Image CreerIconeDemo() {
			Bitmap Image = new(18, 18);

			using Graphics Graphique = Graphics.FromImage(Image);
			Graphique.SmoothingMode = SmoothingMode.AntiAlias;
			Graphique.Clear(Color.Transparent);

			using SolidBrush Brosse = new(Color.FromArgb(215, 230, 240));
			Graphique.FillEllipse(Brosse, 1, 1, 16, 16);

			using Pen Stylo = new(Color.FromArgb(45, 55, 65), 2);
			Graphique.DrawEllipse(Stylo, 2, 2, 14, 14);

			return Image;
		}
	}
}
