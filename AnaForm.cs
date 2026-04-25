using System;
using System.Windows.Forms;
using DevExpress.XtraBars;

namespace Otomasyon
{
    public partial class AnaForm : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public AnaForm()
        {
            InitializeComponent();
        }

        private void btnMusteriCeki_ItemClick(object sender, ItemClickEventArgs e)
        {
            Modul_Cek.frmMusteriCeki frm = new Modul_Cek.frmMusteriCeki();
            frm.ShowDialog();
        }

        private void navItemMusteriCeki_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Modul_Cek.frmMusteriCeki frm = new Modul_Cek.frmMusteriCeki();
            frm.ShowDialog();
        }

        private void btnCariyeCekCikisi_ItemClick(object sender, ItemClickEventArgs e)
        {
            Modul_Cek.frmCariyeCekCikisi frm = new Modul_Cek.frmCariyeCekCikisi();
            frm.ShowDialog();
        }

        private void navItemCariyeCekCikisi_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Modul_Cek.frmCariyeCekCikisi frm = new Modul_Cek.frmCariyeCekCikisi();
            frm.ShowDialog();
        }

        private void btnKendiCekimiz_ItemClick(object sender, ItemClickEventArgs e)
        {
            Modul_Cek.frmKendiCekimiz frm = new Modul_Cek.frmKendiCekimiz();
            frm.ShowDialog();
        }

        private void navItemKendiCekimiz_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Modul_Cek.frmKendiCekimiz frm = new Modul_Cek.frmKendiCekimiz();
            frm.ShowDialog();
        }

        private void btnBankayaCekCikisi_ItemClick(object sender, ItemClickEventArgs e)
        {
            Modul_Cek.frmBankayaCekCikisi frm = new Modul_Cek.frmBankayaCekCikisi();
            frm.ShowDialog();
        }

        private void navItemBankayaCekCikisi_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Modul_Cek.frmBankayaCekCikisi frm = new Modul_Cek.frmBankayaCekCikisi();
            frm.ShowDialog();
        }

        private void btnCekListesi_ItemClick(object sender, ItemClickEventArgs e)
        {
            Modul_Cek.frmCekListesi frm = new Modul_Cek.frmCekListesi();
            frm.MdiParent = this;
            frm.Show();
        }

        private void navItemCekListesi_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Modul_Cek.frmCekListesi frm = new Modul_Cek.frmCekListesi();
            frm.MdiParent = this;
            frm.Show();
        }

        private void btnKasaListesi_ItemClick(object sender, ItemClickEventArgs e)
        {
            Modul_Kasa.frmKasaListesi frm = new Modul_Kasa.frmKasaListesi();
            frm.MdiParent = this;
            frm.Show();
        }

        private void navItemKasaListesi_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Modul_Kasa.frmKasaListesi frm = new Modul_Kasa.frmKasaListesi();
            frm.MdiParent = this;
            frm.Show();
        }

        private void btnBankaListesi_ItemClick(object sender, ItemClickEventArgs e)
        {
            Modul_Banka.frmBankaListesi frm = new Modul_Banka.frmBankaListesi();
            frm.MdiParent = this;
            frm.Show();
        }

        private void navItemBankaListesi_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Modul_Banka.frmBankaListesi frm = new Modul_Banka.frmBankaListesi();
            frm.MdiParent = this;
            frm.Show();
        }

        private void btnCariListesi_ItemClick(object sender, ItemClickEventArgs e)
        {
            Modul_Cari.frmCariListesi frm = new Modul_Cari.frmCariListesi();
            frm.MdiParent = this;
            frm.Show();
        }

        private void navItemCariListesi_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Modul_Cari.frmCariListesi frm = new Modul_Cari.frmCariListesi();
            frm.MdiParent = this;
            frm.Show();
        }

        private void btnStokListesi_ItemClick(object sender, ItemClickEventArgs e)
        {
            Modul_Stok.frmStokListesi frm = new Modul_Stok.frmStokListesi();
            frm.MdiParent = this;
            frm.Show();
        }

        private void navItemStokListesi_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Modul_Stok.frmStokListesi frm = new Modul_Stok.frmStokListesi();
            frm.MdiParent = this;
            frm.Show();
        }

        private void btnStokGruplari_ItemClick(object sender, ItemClickEventArgs e)
        {
            Modul_Stok.frmStokGruplari frm = new Modul_Stok.frmStokGruplari();
            frm.ShowDialog();
        }

        private void navItemStokGruplari_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Modul_Stok.frmStokGruplari frm = new Modul_Stok.frmStokGruplari();
            frm.ShowDialog();
        }

        private void btnCariAcilisKarti_ItemClick(object sender, ItemClickEventArgs e)
        {
            Modul_Cari.frmCariAcilisKarti frm = new Modul_Cari.frmCariAcilisKarti();
            frm.ShowDialog();
        }

        private void navItemCariAcilisKarti_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Modul_Cari.frmCariAcilisKarti frm = new Modul_Cari.frmCariAcilisKarti();
            frm.ShowDialog();
        }

        private void btnCariGruplari_ItemClick(object sender, ItemClickEventArgs e)
        {
            Modul_Cari.frmCariGruplari frm = new Modul_Cari.frmCariGruplari();
            frm.ShowDialog();
        }

        private void navItemCariGruplari_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Modul_Cari.frmCariGruplari frm = new Modul_Cari.frmCariGruplari();
            frm.ShowDialog();
        }

        private void btnStokKarti_ItemClick(object sender, ItemClickEventArgs e)
        {
            Modul_Stok.frmStokKarti frm = new Modul_Stok.frmStokKarti();
            frm.ShowDialog();
        }

        private void navItemStokKarti_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Modul_Stok.frmStokKarti frm = new Modul_Stok.frmStokKarti();
            frm.ShowDialog();
        }

        private void btnBankaAcilisKarti_ItemClick(object sender, ItemClickEventArgs e)
        {
            Modul_Banka.frmBankaAcilisKarti frm = new Modul_Banka.frmBankaAcilisKarti();
            frm.ShowDialog();
        }

        private void navItemBankaAcilisKarti_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Modul_Banka.frmBankaAcilisKarti frm = new Modul_Banka.frmBankaAcilisKarti();
            frm.ShowDialog();
        }

        private void btnBankaIslemi_ItemClick(object sender, ItemClickEventArgs e)
        {
            Modul_Banka.frmBankaIslemi frm = new Modul_Banka.frmBankaIslemi();
            frm.ShowDialog();
        }

        private void navItemBankaIslemi_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Modul_Banka.frmBankaIslemi frm = new Modul_Banka.frmBankaIslemi();
            frm.ShowDialog();
        }

        private void btnParaTransferi_ItemClick(object sender, ItemClickEventArgs e)
        {
            Modul_Banka.frmParaTransferi frm = new Modul_Banka.frmParaTransferi();
            frm.MdiParent = this;
            frm.Show();
        }

        private void navItemParaTransferi_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Modul_Banka.frmParaTransferi frm = new Modul_Banka.frmParaTransferi();
            frm.MdiParent = this;
            frm.Show();
        }

        private void btnKasaTahsilatOdeme_ItemClick(object sender, ItemClickEventArgs e)
        {
            Modul_Kasa.frmKasaTahsilatOdeme frm = new Modul_Kasa.frmKasaTahsilatOdeme();
            frm.ShowDialog();
        }

        private void navItemKasaTahsilatOdeme_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Modul_Kasa.frmKasaTahsilatOdeme frm = new Modul_Kasa.frmKasaTahsilatOdeme();
            frm.ShowDialog();
        }

        private void btnKasaAcilisKarti_ItemClick(object sender, ItemClickEventArgs e)
        {
            Modul_Kasa.frmKasaAcilisKarti frm = new Modul_Kasa.frmKasaAcilisKarti();
            frm.ShowDialog();
        }

        private void navItemKasaAcilisKarti_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Modul_Kasa.frmKasaAcilisKarti frm = new Modul_Kasa.frmKasaAcilisKarti();
            frm.ShowDialog();
        }

        private void btnKasaDevirIslemKarti_ItemClick(object sender, ItemClickEventArgs e)
        {
            Modul_Kasa.frmKasaDevirIslemKarti frm = new Modul_Kasa.frmKasaDevirIslemKarti();
            frm.ShowDialog();
        }

        private void navItemKasaDevirIslem_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Modul_Kasa.frmKasaDevirIslemKarti frm = new Modul_Kasa.frmKasaDevirIslemKarti();
            frm.ShowDialog();
        }
    }
}
