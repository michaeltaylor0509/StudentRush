
using NUnit.Framework;
using UnityEngine;
using System.Reflection;

public class QA_OBS2{
    [Test]
    public void UnObstaculo_SoloPenalizaUnaVez(){

        //objetos necesarios parala prueba
        GameObject manager = new GameObject("ManagerTest");
        GameObject jugador = new GameObject("JugadorTest");
        GameObject cono = new GameObject("ConoTest");

        try{
            //GameManager inicializado para simular una partida activa
            GameManager gm = manager.AddComponent<GameManager>();
            GameManager.Instance = gm;
            gm.isStarted = true;
            gm.isPaused = false;
            gm.isGameOver = false;
            gm.remainingTime = 60f;
         //coliider del jugador
            jugador.tag = "Player";
            Collider col = jugador.AddComponent<BoxCollider>();
           //penalizacion del cono
            ConePenalty p = cono.AddComponent<ConePenalty>();
            p.penalty = 5f;

            MethodInfo metodo = typeof(ConePenalty).GetMethod(
                "OnTriggerEnter",
                BindingFlags.NonPublic | BindingFlags.Instance
            );

            Assert.IsNotNull(metodo);

            // Simulamos dos colisiones con el mismo cono MISMA INSTANCIA
            metodo.Invoke(p, new object[] { col });
            metodo.Invoke(p, new object[] { col });
          //aunq hayan habido dos colisones , solo se debe de restar 5 segundos
            Assert.AreEqual(55f, gm.remainingTime, 0.01f);
        }
        finally {
            Object.DestroyImmediate(cono);
            Object.DestroyImmediate(jugador);
            Object.DestroyImmediate(manager);
            GameManager.Instance = null;
     }
    }
}

