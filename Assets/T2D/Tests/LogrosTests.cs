#nullable enable
using System;
using System.Linq;
using NUnit.Framework;
using T2D.Dominio;

namespace T2D.Tests
{
    /// <summary>UT 1702. In-match achievement progress and one-time unlock behavior.</summary>
    public class LogrosTests
    {
        private RegistroDeLogros _registro = null!;

        [SetUp]
        public void Preparar()
        {
            _registro = new RegistroDeLogros();
            _registro.RegistrarLogro(new Logro(
                "camara-2",
                "Red de cámaras",
                "Construye dos cámaras.",
                TipoCondicionLogro.EstacionesConstruidas,
                2));
            _registro.RegistrarLogro(new Logro(
                "evento-2",
                "Riego certero",
                "Neutraliza dos eventos.",
                TipoCondicionLogro.EventosNeutralizados,
                2));
        }

        [Test]
        public void VerificarCondiciones_AvanzaSoloElTipoCorrespondiente()
        {
            _registro.VerificarCondiciones(TipoCondicionLogro.EstacionesConstruidas);

            Assert.AreEqual(1, _registro.Logros.Single(logro => logro.Identificador == "camara-2").Progreso);
            Assert.AreEqual(0, _registro.Logros.Single(logro => logro.Identificador == "evento-2").Progreso);
        }

        [Test]
        public void VerificarCondiciones_DesbloqueaYNotificaUnaSolaVez()
        {
            var notificaciones = 0;
            _registro.LogroDesbloqueado += _ => notificaciones++;

            _registro.VerificarCondiciones(TipoCondicionLogro.EventosNeutralizados);
            _registro.VerificarCondiciones(TipoCondicionLogro.EventosNeutralizados);
            _registro.VerificarCondiciones(TipoCondicionLogro.EventosNeutralizados);

            var logro = _registro.Logros.Single(item => item.Identificador == "evento-2");
            Assert.IsTrue(logro.Desbloqueado);
            Assert.AreEqual(2, logro.Progreso);
            Assert.AreEqual(1, notificaciones);
        }

        [Test]
        public void VerificarCondiciones_AgrupaProgresoYNoSuperaElObjetivo()
        {
            var notificaciones = 0;
            _registro.LogroDesbloqueado += _ => notificaciones++;

            _registro.VerificarCondiciones(TipoCondicionLogro.EstacionesConstruidas, 10);

            var logro = _registro.Logros.Single(item => item.Identificador == "camara-2");
            Assert.AreEqual(2, logro.Progreso);
            Assert.IsTrue(logro.Desbloqueado);
            Assert.AreEqual(1, notificaciones);
        }

        [Test]
        public void RegistrarLogro_RechazaIdentificadoresDuplicados()
        {
            Assert.Throws<InvalidOperationException>(() =>
                _registro.RegistrarLogro(new Logro(
                    "camara-2",
                    "Otro logro",
                    string.Empty,
                    TipoCondicionLogro.EstacionesConstruidas,
                    1)));
        }

        [Test]
        public void Logro_RechazaObjetivosInvalidos()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new Logro("invalido", "Inválido", string.Empty, TipoCondicionLogro.EstacionesConstruidas, 0));
        }
    }
}
