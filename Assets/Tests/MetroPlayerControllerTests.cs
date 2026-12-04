#if UNITY_EDITOR   // este código solo existe dentro del editor, la build lo ignora porque es qyue me esta dando error la mierda esta
using NUnit.Framework;
using UnityEngine;

public class MetroPlayerControllerTests
{
    private MetroPlayerController jugador;
    private GameObject objetoJugador;
    private GameObject modelo;

    [SetUp]
    public void PrepararTest()
    {
        objetoJugador = new GameObject("JugadorTest");

        objetoJugador.AddComponent<Rigidbody>();

        jugador = objetoJugador.AddComponent<MetroPlayerController>();

        modelo = new GameObject("ModeloJugador");
        modelo.transform.SetParent(objetoJugador.transform);

        jugador.modeloJugador = modelo.transform;

        jugador.Start();
    }

    [TearDown]
    public void LimpiarTest()
    {
        Object.DestroyImmediate(objetoJugador);
        Object.DestroyImmediate(modelo);
    }

    // TEST 1: Comprueba que el jugador comienza en el carril central.
    [Test]
    public void Test_CarrilInicial()
    {
        Assert.AreEqual(1, jugador.carrilActual);
    }

    // TEST 2: Comprueba que las tres posiciones de los carriles están correctamente establecidas.
    [Test]
    public void Test_PosicionesCarriles()
    {
        Assert.AreEqual(3, jugador.posicionesCarriles.Length);
        Assert.AreEqual(-1f, jugador.posicionesCarriles[0]);
        Assert.AreEqual(0f, jugador.posicionesCarriles[1]);
        Assert.AreEqual(1f, jugador.posicionesCarriles[2]);
    }

    // TEST 3: Comprueba que la velocidad de cambio de carril tiene el valor establecido.
    [Test]
    public void Test_VelocidadCambioCarril()
    {
        Assert.AreEqual(5f, jugador.velocidadCambioCarril);
    }

    // TEST 4: Comprueba que la velocidad de avance del jugador tiene el valor establecido.
    [Test]
    public void Test_VelocidadAvance()
    {
        Assert.AreEqual(20f, jugador.velocidadAvance);
    }

    // TEST 5: Comprueba que al iniciar un temblor se activa el evento y se establece su duración.
    [Test]
    public void Test_IniciarEventoTemblor()
    {
        jugador.IniciarEventoTemblor(2f);

        Assert.IsTrue(jugador.eventoTemblorActivo);
        Assert.AreEqual(2f, jugador.tiempoReaccion);
    }

    // TEST 6: Comprueba que al iniciar el tambaleo se activa y su contador comienza en cero.
    [Test]
    public void Test_IniciarTambaleo()
    {
        jugador.IniciarTambaleo();

        Assert.IsTrue(jugador.tambaleandose);
        Assert.AreEqual(0f, jugador.tiempoTambaleo);
    }

    // TEST 7: Comprueba que el jugador se inclina hacia el lado correcto al agarrarse a una barra situada a la izquierda.
    [Test]
    public void Test_AgarreBarraIzquierda()
    {
        jugador.posicionBarra = -4.87f;

        jugador.IniciarAnimacionAgarre();

        Assert.AreEqual(25f, jugador.inclinacionObjetivo);
    }

    // TEST 8: Comprueba que el jugador se inclina hacia el lado correcto al agarrarse a una barra situada a la derecha.
    [Test]
    public void Test_AgarreBarraDerecha()
    {
        jugador.posicionBarra = 4.87f;

        jugador.IniciarAnimacionAgarre();

        Assert.AreEqual(-25f, jugador.inclinacionObjetivo);
    }

    // TEST 9: Comprueba la inclinación del jugador al agarrarse a una barra central desde el carril izquierdo.
    [Test]
    public void Test_AgarreBarraCentralCarrilIzquierdo()
    {
        jugador.posicionBarra = 0f;
        jugador.carrilActual = 0;

        jugador.IniciarAnimacionAgarre();

        Assert.AreEqual(-25f, jugador.inclinacionObjetivo);
    }

    // TEST 10: Comprueba la inclinación del jugador al agarrarse a una barra central desde el carril derecho.
    [Test]
    public void Test_AgarreBarraCentralCarrilDerecho()
    {
        jugador.posicionBarra = 0f;
        jugador.carrilActual = 2;

        jugador.IniciarAnimacionAgarre();

        Assert.AreEqual(25f, jugador.inclinacionObjetivo);
    }

    // TEST 11: Comprueba que desde el carril central el jugador puede inclinarse hacia cualquiera de los dos lados.
    [Test]
    public void Test_AgarreBarraCentralCarrilCentral()
    {
        jugador.posicionBarra = 0f;
        jugador.carrilActual = 1;

        jugador.IniciarAnimacionAgarre();

        Assert.IsTrue(
            jugador.inclinacionObjetivo == -25f ||
            jugador.inclinacionObjetivo == 25f
        );
    }
}
#endif             // fin de la zona solo-editor