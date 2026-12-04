
using NUnit.Framework;
using UnityEngine;
using System.Reflection;

public class QA_OBS1{
    [Test]
    public void DosObstaculos_RestanDiezSegundos(){

        //objetos necesarios para poder realizar la prueba
        GameObject manager = new GameObject("ManagerTest");
        GameObject jugador = new GameObject("JugadorTest");
        GameObject cono1 = new GameObject("Cono1");
        GameObject cono2 = new GameObject("Cono2");

        try{
            //GameManager inicializado para simular una partida activa
            GameManager gm = manager.AddComponent<GameManager>();
            GameManager.Instance = gm;
            gm.isStarted = true;
            gm.isPaused = false;
            gm.isGameOver = false;
            gm.remainingTime = 60f;
            
        // añadimos el collider e identificamos al jugador
            jugador.tag = "Player";
            Collider col = jugador.AddComponent<BoxCollider>();
            // script de penalización a ambos conos
            ConePenalty p1 = cono1.AddComponent<ConePenalty>();
            ConePenalty p2 = cono2.AddComponent<ConePenalty>();

            p1.penalty = 5f;
            p2.penalty = 5f;

        //  metodo de colision
            MethodInfo metodo = typeof(ConePenalty).GetMethod(
                "OnTriggerEnter",
                BindingFlags.NonPublic | BindingFlags.Instance
            );

            Assert.IsNotNull(metodo);

        // Simulamos que alex choca con los dos conos
            metodo.Invoke(p1, new object[] { col });
            metodo.Invoke(p2, new object[] { col });

            Assert.AreEqual(50f, gm.remainingTime, 0.01f);
        }
        finally{
         Object.DestroyImmediate(cono1);
         Object.DestroyImmediate(cono2);
        Object.DestroyImmediate(jugador);
        Object.DestroyImmediate(manager);
        GameManager.Instance = null;
           }
      }  
}
