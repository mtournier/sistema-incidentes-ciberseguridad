using Dominio.Enums;

namespace Dominio
{
    public class Sistema
    {
        private static Sistema _instancia;
        private List<Persona> _personas = new List<Persona>();
        private List<Activo> _activos =  new List<Activo>();
        private List<Incidente> _incidentes = new List<Incidente>();
        public List<Persona> Personas { get { return new List<Persona>(_personas); } }
        public List<Activo> Activos { get { return new List<Activo>(_activos); } }
        public List<Incidente> Incidentes { get { return new List<Incidente>(_incidentes); } }
        public static Sistema Instancia
        {
            get
            {
                if (_instancia == null)
                {
                    _instancia = new Sistema();
                }
                return _instancia;
            }
        }


        private Sistema()
        {
            PrecargaDeDatos();
        }
        // a) Listado de todas las personas, mostrando sus activos.
        public List<Persona> ObtenerPersonasConSusActivos()
        {
            return new List<Persona>(this.Personas);
        }
        // b) Dada una persona, listar todos los incidentes en que se vio afectada.
        public List<Incidente> ObtenerIncidentesDePersona(Persona afectada)
        {
            List<Activo> activosDePersona = afectada.ObtenerActivos();
            List<Incidente> listado = new List<Incidente>();
            foreach(Incidente unIncidente in this._incidentes)
            {
                if (activosDePersona.Contains(unIncidente.ActivoAfectado))
                {
                    listado.Add(unIncidente);
                }
            }
            return listado;
        }
        // c) Alta de persona.
        public void AltaPersona(Persona nuevo)
        {
            nuevo.Validar();
            if (this._personas.Contains(nuevo))
            {
                throw new Exception("Ya existe una persona con esta cédula.");
            }
            this._personas.Add(nuevo);
        }
        // d) Listar los activos que carecen de backup.
        public List<Activo> ActivosQueCarecenDeBackup()
        {
            List<Activo> listado = new List<Activo>();
            foreach(Activo unActivo in this._activos)
            {
                if (!(unActivo.TieneBackup))
                {
                    listado.Add(unActivo);
                }
            }
            return listado;
        }

        public void PrecargaDeDatos()
        {
            PrecargaPersonas();
            PrecargaActivosYCuentas();
            PrecargaIncidentes();
        }
        private void PrecargaPersonas()
        {
            AltaPersona(new Persona("1.234.567-8", "Valentina Rodríguez", "asdasd41asd" ,Rol.OPERADOR, "valentina.rodriguez@gmail.com", "098 123 456", new List<Cuenta>()));
            AltaPersona(new Persona("2.345.678-9", "Matías Fernández", "asdasdas4d", Rol.OPERADOR, "matias.fernandez@hotmail.com", "091 234 567", new List<Cuenta>()));
            AltaPersona(new Persona("3.456.789-0", "Lucía Martínez", "asdasdasd5", Rol.OPERADOR, "lucia.martinez@outlook.com", "094 345 678", new List<Cuenta>()));
            AltaPersona(new Persona("4.567.890-1", "Sebastián López", "asdasda6sd", Rol.OPERADOR, "sebastian.lopez@gmail.com", "099 456 789", new List<Cuenta>()));
            AltaPersona(new Persona("5.678.901-2", "Camila Pérez", "asdasdasd7", Rol.OPERADOR, "camila.perez@yahoo.com", "095 567 890", new List<Cuenta>()));
            AltaPersona(new Persona("6.789.012-3", "Nicolás García", "asdasdasd6", Rol.OPERADOR, "nicolas.garcia@gmail.com", "092 678 901", new List<Cuenta>()));
            AltaPersona(new Persona("7.890.123-4", "Florencia Torres", "asdasdasd5", Rol.OPERADOR, "florencia.torres@hotmail.com", "096 789 012", new List<Cuenta>()));
            AltaPersona(new Persona("8.901.234-5", "Andrés Ramírez", "asdasdasd4", Rol.OPERADOR, "andres.ramirez@outlook.com", "093 890 123", new List<Cuenta>()));
            AltaPersona(new Persona("9.012.345-6", "Isabella Díaz", "asdasdasd3", Rol.OPERADOR, "isabella.diaz@gmail.com", "097 901 234", new List<Cuenta>()));
            AltaPersona(new Persona("1.123.456-7", "Felipe Morales", "asdasdasd2", Rol.ADMIN, "felipe.morales@yahoo.com", "098 012 345", new List<Cuenta>()));
        }
        private void PrecargaActivosYCuentas()
        {
            // ── Activos ──────────────────────────────────────────────────────────────

            Activo act1 = new Activo("Laptop Dell Valentina", TipoActivo.PC, 4, true);
            Activo act2 = new Activo("Servidor Web Producción", TipoActivo.SERVER, 5, true);
            Activo act3 = new Activo("iPhone 14 Matías", TipoActivo.MOVIL, 2, false);
            Activo act4 = new Activo("Workstation Lucía", TipoActivo.PC, 3, true);
            Activo act5 = new Activo("Servidor Base de Datos", TipoActivo.SERVER, 5, true);
            Activo act6 = new Activo("Samsung Galaxy Sebastián", TipoActivo.MOVIL, 2, false);
            Activo act7 = new Activo("PC Escritorio Camila", TipoActivo.PC, 2, false);
            Activo act8 = new Activo("Servidor de Respaldo", TipoActivo.SERVER, 4, true);
            Activo act9 = new Activo("Tablet Corporativa Nicolás", TipoActivo.MOVIL, 3, true);
            Activo act10 = new Activo("MacBook Pro Florencia", TipoActivo.PC, 4, true);
            Activo act11 = new Activo("Servidor de Correo", TipoActivo.SERVER, 5, true);
            Activo act12 = new Activo("Laptop HP Andrés", TipoActivo.PC, 3, false);
            Activo act13 = new Activo("iPhone 15 Isabella", TipoActivo.MOVIL, 1, false);
            Activo act14 = new Activo("PC Desarrollo Felipe", TipoActivo.PC, 3, true);
            Activo act15 = new Activo("Servidor de Archivos", TipoActivo.SERVER, 4, true);

            // Agregarlos a la lista del sistema
            _activos.AddRange(new[] { act1, act2, act3, act4, act5, act6, act7, act8, act9, act10, act11, act12, act13, act14, act15 });

            // ── Cuentas ──────────────────────────────────────────────────────────────

            Cuenta cue1 = new Cuenta("Valentina Rodríguez", true, new DateTime(2024, 11, 3), new List<Activo> { act1 });
            Cuenta cue2 = new Cuenta("Matías Fernández", false, new DateTime(2024, 8, 17), new List<Activo> { act3 });
            Cuenta cue3 = new Cuenta("Lucía Martínez", true, new DateTime(2025, 1, 22), new List<Activo> { act4, act8 });
            Cuenta cue4 = new Cuenta("Sebastián López", false, new DateTime(2024, 6, 5), new List<Activo> { act6 });
            Cuenta cue5 = new Cuenta("Camila Pérez", true, new DateTime(2025, 3, 10), new List<Activo> { act7 });
            Cuenta cue6 = new Cuenta("Nicolás García", true, new DateTime(2024, 12, 28), new List<Activo> { act9, act15 });
            Cuenta cue7 = new Cuenta("Florencia Torres", false, new DateTime(2024, 9, 14), new List<Activo> { act10 });
            Cuenta cue8 = new Cuenta("Andrés Ramírez", true, new DateTime(2025, 2, 7), new List<Activo> { act12 });
            Cuenta cue9 = new Cuenta("Isabella Díaz", false, new DateTime(2024, 7, 30), new List<Activo> { act13 });
            Cuenta cue10 = new Cuenta("Felipe Morales", true, new DateTime(2025, 4, 1), new List<Activo> { act14 });
            Cuenta cue11 = new Cuenta("Valentina Rodríguez", true, new DateTime(2025, 1, 15), new List<Activo> { act2, act5 });
            Cuenta cue12 = new Cuenta("Lucía Martínez", true, new DateTime(2024, 10, 20), new List<Activo> { act11 });

            _personas[0].AgregarCuenta(cue1);
            _personas[0].AgregarCuenta(cue11);
            _personas[1].AgregarCuenta(cue2);
            _personas[2].AgregarCuenta(cue3);
            _personas[2].AgregarCuenta(cue12);
            _personas[3].AgregarCuenta(cue4);
            _personas[4].AgregarCuenta(cue5);
            _personas[5].AgregarCuenta(cue6);
            _personas[6].AgregarCuenta(cue7);
            _personas[7].AgregarCuenta(cue8);
            _personas[8].AgregarCuenta(cue9);
            _personas[9].AgregarCuenta(cue10);
        }
        private void PrecargaIncidentes()
        {
            // Referenciarlos desde _activos por índice
            Activo act1 = _activos[0];
            Activo act2 = _activos[1];
            Activo act3 = _activos[2];
            Activo act4 = _activos[3];
            Activo act5 = _activos[4];
            Activo act6 = _activos[5];
            Activo act7 = _activos[6];
            Activo act8 = _activos[7];
            Activo act9 = _activos[8];
            Activo act10 = _activos[9];
            Activo act11 = _activos[10];
            Activo act12 = _activos[11];
            Activo act13 = _activos[12];
            Activo act14 = _activos[13];
            Activo act15 = _activos[14];

            // ── Phishing ─────────────────────────────────────────────────────────────
            Phishing phi1 = new Phishing(
                new DateTime(2024, 8, 5),
                act3,
                "Correo fraudulento suplantando al banco con enlace a sitio falso.",
                Estado.CERRADO, 3, 4,
                "Email corporativo",
                true, false);

            Phishing phi2 = new Phishing(
                new DateTime(2024, 9, 12),
                act7,
                "Mensaje SMS con link malicioso simulando una alerta de cuenta suspendida.",
                Estado.CERRADO, 2, 3,
                "SMS",
                false, false);

            Phishing phi3 = new Phishing(
                new DateTime(2024, 10, 1),
                act1,
                "Email imitando al área de IT solicitando cambio urgente de contraseña.",
                Estado.CONTENIDO, 4, 5,
                "Email corporativo",
                true, true);

            Phishing phi4 = new Phishing(
                new DateTime(2024, 10, 18),
                act10,
                "Ataque de spear phishing dirigido a la gerencia con adjunto malicioso.",
                Estado.EN_ANALISIS, 5, 4,
                "Email corporativo",
                true, true);

            Phishing phi5 = new Phishing(
                new DateTime(2024, 11, 3),
                act6,
                "WhatsApp con enlace falso de premio de empresa conocida.",
                Estado.CERRADO, 1, 3,
                "WhatsApp",
                false, false);

            Phishing phi6 = new Phishing(
                new DateTime(2024, 11, 20),
                act13,
                "Página web clonada de proveedor de servicios solicitando credenciales VPN.",
                Estado.CONTENIDO, 4, 4,
                "Navegador web",
                true, false);

            Phishing phi7 = new Phishing(
                new DateTime(2024, 12, 7),
                act4,
                "Correo phishing simulando notificación de Microsoft 365 con link de login falso.",
                Estado.CERRADO, 3, 5,
                "Email corporativo",
                false, false);

            Phishing phi8 = new Phishing(
                new DateTime(2024, 12, 21),
                act12,
                "Llamada telefónica con vishing solicitando código de autenticación.",
                Estado.EN_ANALISIS, 3, 3,
                "Llamada telefónica",
                true, false);

            Phishing phi9 = new Phishing(
                new DateTime(2025, 1, 8),
                act9,
                "Email masivo con factura adjunta infectada dirigido al área contable.",
                Estado.ABIERTO, 4, 4,
                "Email corporativo",
                false, true);

            Phishing phi10 = new Phishing(
                new DateTime(2025, 1, 25),
                act14,
                "Formulario falso de Google Forms solicitando credenciales de acceso al sistema.",
                Estado.EN_ANALISIS, 3, 4,
                "Formulario web",
                true, false);

            Phishing phi11 = new Phishing(
                new DateTime(2025, 2, 10),
                act7,
                "Correo con enlace a OneDrive falso para robo de sesión activa.",
                Estado.ABIERTO, 2, 3,
                "Email corporativo",
                false, false);

            Phishing phi12 = new Phishing(
                new DateTime(2025, 2, 28),
                act1,
                "Ataque de clone phishing replicando comunicación legítima de RRHH.",
                Estado.EN_ANALISIS, 4, 5,
                "Email corporativo",
                true, true);

            Phishing phi13 = new Phishing(
                new DateTime(2025, 3, 14),
                act6,
                "SMS con código QR malicioso simulando acceso a beneficios corporativos.",
                Estado.ABIERTO, 2, 2,
                "SMS",
                false, false);

            Phishing phi14 = new Phishing(
                new DateTime(2025, 3, 29),
                act10,
                "Correo de spear phishing con PDF trampa dirigido al equipo de desarrollo.",
                Estado.ABIERTO, 5, 5,
                "Email corporativo",
                true, true);

            Phishing phi15 = new Phishing(
                new DateTime(2025, 4, 11),
                act13,
                "Aplicación móvil falsa de gestión interna distribuida por canal no oficial.",
                Estado.ABIERTO, 3, 3,
                "Tienda de aplicaciones no oficial",
                false, false);

            // ── Ransomware ───────────────────────────────────────────────────────────

            Ramsomware ram1 = new Ramsomware(
                new DateTime(2024, 7, 3),
                act5,
                "Ransomware LockBit detectado en servidor de base de datos tras acceso RDP expuesto.",
                Estado.CERRADO, 5, 5,
                true, true);

            Ramsomware ram2 = new Ramsomware(
                new DateTime(2024, 7, 22),
                act1,
                "Cifrado parcial de archivos locales en laptop tras ejecución de adjunto malicioso.",
                Estado.CERRADO, 3, 3,
                true, false);

            Ramsomware ram3 = new Ramsomware(
                new DateTime(2024, 8, 9),
                act2,
                "Ransomware detectado en servidor web de producción. Sitio caído por 6 horas.",
                Estado.CONTENIDO, 5, 4,
                true, true);

            Ramsomware ram4 = new Ramsomware(
                new DateTime(2024, 8, 30),
                act15,
                "Cifrado masivo de documentos compartidos en servidor de archivos corporativo.",
                Estado.CONTENIDO, 5, 5,
                true, true);

            Ramsomware ram5 = new Ramsomware(
                new DateTime(2024, 9, 15),
                act4,
                "Infección por ransomware Ryuk propagada desde red local sin segmentación.",
                Estado.CERRADO, 4, 4,
                true, false);

            Ramsomware ram6 = new Ramsomware(
                new DateTime(2024, 9, 28),
                act8,
                "Intento de ransomware bloqueado en servidor de respaldo por antivirus actualizado.",
                Estado.CERRADO, 2, 3,
                false, false);

            Ramsomware ram7 = new Ramsomware(
                new DateTime(2024, 10, 14),
                act12,
                "Ransomware ALPHV cifró carpetas de proyecto en laptop del equipo de infraestructura.",
                Estado.CONTENIDO, 4, 4,
                true, true);

            Ramsomware ram8 = new Ramsomware(
                new DateTime(2024, 10, 31),
                act11,
                "Servidor de correo comprometido con ransomware. Exfiltración de emails detectada.",
                Estado.EN_ANALISIS, 5, 5,
                true, true);

            Ramsomware ram9 = new Ramsomware(
                new DateTime(2024, 11, 18),
                act14,
                "Ransomware ejecutado desde entorno de desarrollo. Código fuente parcialmente cifrado.",
                Estado.EN_ANALISIS, 4, 3,
                true, false);

            Ramsomware ram10 = new Ramsomware(
                new DateTime(2024, 12, 5),
                act7,
                "Variante de ransomware sin cifrado completo. Solo notas de rescate depositadas.",
                Estado.CERRADO, 1, 2,
                false, false);

            Ramsomware ram11 = new Ramsomware(
                new DateTime(2024, 12, 19),
                act10,
                "Ransomware Black Basta detectado en MacBook de área financiera con datos sensibles.",
                Estado.EN_ANALISIS, 5, 4,
                true, true);

            Ramsomware ram12 = new Ramsomware(
                new DateTime(2025, 1, 10),
                act5,
                "Segundo incidente en servidor de base de datos. Vector: credencial comprometida por phi3.",
                Estado.EN_ANALISIS, 5, 5,
                true, true);

            Ramsomware ram13 = new Ramsomware(
                new DateTime(2025, 1, 27),
                act9,
                "Ransomware en tablet corporativa propagado desde red WiFi no segura.",
                Estado.CONTENIDO, 3, 3,
                true, false);

            Ramsomware ram14 = new Ramsomware(
                new DateTime(2025, 2, 13),
                act2,
                "Reinfección del servidor web por ransomware polimórfico eludiendo antivirus.",
                Estado.ABIERTO, 5, 5,
                true, true);

            Ramsomware ram15 = new Ramsomware(
                new DateTime(2025, 2, 28),
                act15,
                "Ransomware Medusa cifró backups en servidor de archivos al acceder con cuenta sin MFA.",
                Estado.ABIERTO, 5, 4,
                true, true);

            Ramsomware ram16 = new Ramsomware(
                new DateTime(2025, 3, 17),
                act4,
                "Ataque de doble extorsión: cifrado de datos y amenaza de publicación.",
                Estado.ABIERTO, 5, 5,
                true, true);

            Ramsomware ram17 = new Ramsomware(
                new DateTime(2025, 3, 31),
                act12,
                "Ransomware contenido en fase temprana gracias a detección por EDR corporativo.",
                Estado.CONTENIDO, 2, 3,
                false, false);

            Ramsomware ram18 = new Ramsomware(
                new DateTime(2025, 4, 14),
                act8,
                "Intento de ransomware sobre servidor de respaldo aprovechando vulnerabilidad CVE-2024-3094.",
                Estado.ABIERTO, 4, 4,
                false, true);
            _incidentes.AddRange(new Incidente[] 
            {
                phi1, phi2, phi3, phi4, phi5, phi6, phi7, phi8,
                phi9, phi10, phi11, phi12, phi13, phi14, phi15,
                ram1, ram2, ram3, ram4, ram5, ram6, ram7, ram8, ram9,
                ram10, ram11, ram12, ram13, ram14, ram15, ram16, ram17, ram18
            });
            foreach(Incidente unIncidente in this._incidentes)
            {
                unIncidente.Severidad = unIncidente.CalcularSeveridad();
            }
        }
        public void OrdenarActivosPorId()
        {
            this._activos.Sort();
        }
        public void OrdenarIncidentesPorCalculoDeSeveridadDecreciente()
        {
            this._incidentes.Sort();
        }
        public Persona Login(string ci, string password)
        {
            foreach(Persona persona in this._personas)
            {
                if (persona.Cedula == ci && persona.Password == password)
                {
                    return persona;
                }
            }
            throw new Exception("Credenciales inválidas.");
        }

        public Persona BuscarPersona(string cedula)
        {
            foreach(Persona persona in this._personas)
            {
                if (persona.Cedula == cedula)
                {
                    return persona;
                }
            }
            throw new Exception("No se encontro una persona por la cédula: " + cedula);
        }
    }
}