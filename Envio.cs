using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuickDrop
{
    public class Envio
    {
        private string _direccion;

        public string Direccion
        {
            get { return _direccion; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _direccion = "Dirección no especificada";
                }
                else
                {
                    _direccion = value;
                }
            }
        }

        public Envio(string direccion)
        {
            Direccion = direccion;
        }

        public virtual string ProcesarEntrega()
        {
            return $"Procesando envío hacia {Direccion}.";
        }
    }
}