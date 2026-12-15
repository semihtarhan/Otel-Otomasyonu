using Nocturnia.Controls;
using Nocturnia.Helpers;
using Nocturnia.Models.Entities;
using Nocturnia.Models.Enums;
using Nocturnia.Services;

namespace Nocturnia.Forms.Modals;

/// <summary>Personel hesabı oluşturma/düzenleme. Rol listesi oturumdaki kullanıcının yetkisine göre gelir.</summary>
public partial class EmployeeEditorModal : Form
{
    private readonly AppServices _services = null!;
    private sealed record RoleItem(UserRole Role)
    {
        public override string ToString() => Role.Tr();
    }

    private readonly Employee? _employee;

    public EmployeeEditorModal()
    {
        InitializeComponent();
    }

    public EmployeeEditorModal(AppServices services, Employee? employee) : this()
    {
        _services = services;
        _employee = employee;
        Text = lblHeader.Text = employee is null ? "Yeni Personel" : $"{employee.FullName} · Düzenle";
        dtpHire.Value = DateTime.Today;
        foreach (var role in services.Employees.AssignableRoles()) cmbRole.Items.Add(new RoleItem(role));
        if (employee is not null)
        {
            lblPassword.Text = "Yeni parola";
            txtPassword.PlaceholderText = "Boş bırakılırsa değişmez";
            txtFirstName.Text = employee.FirstName;
            txtLastName.Text = employee.LastName;
            txtPhone.Text = employee.Phone ?? "";
            txtEmail.Text = employee.Email;
            dtpHire.Value = employee.HireDate.ToDateTime(TimeOnly.MinValue);
            chkActive.Checked = employee.IsActive;
            var current = cmbRole.Items.Cast<RoleItem>().FirstOrDefault(r => r.Role == employee.Role);
            if (current is null) cmbRole.Items.Add(current = new RoleItem(employee.Role));
            cmbRole.SelectedItem = current;
        }
        else if (cmbRole.Items.Count > 0) cmbRole.SelectedIndex = 0;
    }

    /// <summary>"Kaydet": işlem sürerken buton kilitlenir, hata Türkçe mesajla gösterilir; başarılıysa pencere OK ile kapanır.</summary>
    private async void btnSave_Click(object sender, EventArgs e)
    {
        btnSave.Enabled = false;   // İşlem sürerken ikinci tıklamayı engeller
        var ok = await Ui.RunAsync(this, async () =>
        {
            var role = (cmbRole.SelectedItem as RoleItem)?.Role ?? throw new BusinessException("Rol seçin.");
            await _services.Employees.SaveAsync(new Employee
            {
                Id = _employee?.Id ?? 0, FirstName = txtFirstName.Text, LastName = txtLastName.Text, Phone = txtPhone.Text,
                Email = txtEmail.Text, Role = role, HireDate = dtpHire.Date(), IsActive = chkActive.Checked
            }, string.IsNullOrEmpty(txtPassword.Text) ? null : txtPassword.Text);
        });
        if (ok)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
        else
        {
            btnSave.Enabled = true;
        }
    }

    /// <summary>"Vazgeç": hiçbir şey kaydedilmeden pencere kapanır.</summary>
    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
