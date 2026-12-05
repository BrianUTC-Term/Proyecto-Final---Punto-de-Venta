namespace WinFormsApp1.Formularios
{
    internal static class AjusteVentana
    {
        public static void Aplican(Form form)
        {
            int ancho = 0;
            int alto = 0;

            foreach (Control control in form.Controls)
            {
                if (control.Dock != DockStyle.None)
                    continue;

                ancho = Math.Max(ancho, control.Right);
                alto = Math.Max(alto, control.Bottom);
            }

            form.FormBorderStyle = FormBorderStyle.Sizable;
            form.MaximizeBox = true;
            form.AutoScroll = true;

            if (ancho > 0 && alto > 0)
            {
                int nuevoAncho = Math.Max(form.ClientSize.Width, ancho + 16);
                int nuevoAlto = Math.Max(form.ClientSize.Height, alto + 16);
                form.ClientSize = new Size(nuevoAncho, nuevoAlto);
            }

            var area = Screen.FromControl(form).WorkingArea;
            form.Width = Math.Min(form.Width, area.Width);
            form.Height = Math.Min(form.Height, area.Height);

            var referencia = form.Owner?.Bounds ?? area;
            int x = referencia.Left + (referencia.Width - form.Width) / 2;
            int y = referencia.Top + (referencia.Height - form.Height) / 2;
            x = Math.Max(area.Left, Math.Min(x, area.Right - form.Width));
            y = Math.Max(area.Top, Math.Min(y, area.Bottom - form.Height));
            form.Location = new Point(x, y);
        }
    }
}
