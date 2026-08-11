using Dominio.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dominio
{
    public class Persona
    {
        private string _cedula;
        private string _nombre;
        private string _password;
        private Rol _rol;
        private string _email;
        private string _telefono;
        private List<Cuenta> _cuentas;

        public string Cedula
        {
            get { return this._cedula; }
            set { this._cedula = value; }
        }
        public string Nombre
        {
            get { return this._nombre; }
            set { this._nombre = value; }
        }
        public string Password
        {
            get { return this._password; }
            set { this._password = value; }
        }
        public Rol Rol 
        { 
            get { return this._rol; }
            set { this._rol = value; }
        }
        public string Email
        {
            get { return this._email; }
            set { this._email = value; }
        }
        public string Telefono
        {
            get { return this._telefono; }
            set { this._telefono = value; }
        }
        public List<Cuenta> Cuentas
        {
            get { return new List<Cuenta>(this._cuentas); }
        }
        public Persona(string cedula, string nombre, string password, Rol rol, string email, string telefono, List<Cuenta> cuentas)
        {
            this.Cedula = cedula;
            this.Nombre = nombre;
            this.Password = password;
            this.Rol = rol;
            this.Email = email;
            this.Telefono = telefono;
            this._cuentas = cuentas;
        }
        public void Validar()
        {
            ValidarNombre();
            ValidarCorreo();
        }

        private void ValidarNombre()
        {
            if (string.IsNullOrEmpty(this._nombre)) throw new Exception("El nombre no puede ser vacío.");
        }
        private void ValidarCorreo()
        {
            if (string.IsNullOrEmpty(this._email) || !(this._email.Contains("@"))) throw new Exception("El correo está vacio o no contiene @");
        }
        public override bool Equals(Object? obj)
        {
            if (obj == null || !(obj is Persona)) return false;
            Persona otro = obj as Persona;
            return this._cedula.Equals(otro._cedula);
        }
        public List<Activo> ObtenerActivos()
        {
            List<Activo> listado = new List<Activo>();
            foreach(Cuenta unaCuenta  in this._cuentas)
            {
                unaCuenta.AgregarActivosALista(listado);
            }
            return listado;
        }
        public override string ToString()
        {
            string activos = "";
            foreach(Activo unActivo in ObtenerActivos())
            {
                activos+= unActivo.ToString() + "\n";

            }
            return "Cédula: " + this.Cedula + " / Nombre: " + this.Nombre + "\nSus activos: \n" + activos;
        }

        public void AgregarCuenta(Cuenta cuenta)
        {
            this._cuentas.Add(cuenta);
        }

        // Nuevo método para buscar una cuenta por su ID
        public Cuenta BuscarCuenta(int idCuenta)
        {
            foreach (Cuenta unaCuenta in this._cuentas)
            {
                if (unaCuenta.Id == idCuenta)
                    return unaCuenta;
            }
            throw new Exception("No se encontró la cuenta con id: " + idCuenta);
        }
    }
}
