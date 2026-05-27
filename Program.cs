using System;
using System.Collections.Generic;
using SFML.Graphics;
using SFML.Window;
using SFML.System;

namespace HelloSFML
{
    class Program
    {
        struct Nemico
        {
            public RectangleShape shape;
            public float velocita;
            public int targetIndex;
            public bool arrivato;
            public int vita;
        }

        struct SlotTorre
        {
            public CircleShape shape;
            public bool occupato;
        }

        struct Torre
        {
            public CircleShape shape;
            public int danno;
            public float range;
            public float cooldown;
            public float timer;
            public int costo;
        }

        static void Main(string[] args)
        {
            RenderWindow finestra = new RenderWindow(new VideoMode(new Vector2u(1000, 700)), "Tower Defense");

            finestra.SetFramerateLimit(60);

            finestra.Closed += (s, e) => finestra.Close();

            Font font = new Font("C:/Windows/Fonts/Arial.ttf");

            //MENU PRINCIPALE

            Text titolo = new Text(font, "TOWER DEFENSE", 40);
            titolo.Position = new Vector2f(300, 100);

            Text start = new Text(font, "START", 30);
            start.Position = new Vector2f(430, 260);
            start.FillColor = Color.Green;

            Text exit = new Text(font, "EXIT", 30);
            exit.Position = new Vector2f(440, 320);
            exit.FillColor = Color.Red;

            bool giocoAvviato = false;

            //SOLDI

            int soldi = 300;

            Text soldiText = new Text(font, "", 22);
            soldiText.Position = new Vector2f(20, 20);

            //STRADA 

            List<RectangleShape> strade = new List<RectangleShape>();

            RectangleShape s1 = new RectangleShape(new Vector2f(400, 8));
            s1.Position = new Vector2f(50, 600);

            RectangleShape s2 = new RectangleShape(new Vector2f(8, 250));
            s2.Position = new Vector2f(450, 350);

            RectangleShape s3 = new RectangleShape(new Vector2f(300, 8));
            s3.Position = new Vector2f(450, 350);

            RectangleShape s4 = new RectangleShape(new Vector2f(8, 200));
            s4.Position = new Vector2f(750, 150);

            RectangleShape s5 = new RectangleShape(new Vector2f(180, 8));
            s5.Position = new Vector2f(570, 150);

            strade.Add(s1);
            strade.Add(s2);
            strade.Add(s3);
            strade.Add(s4);
            strade.Add(s5);

            foreach (var s in strade)
                s.FillColor = Color.White;

            //PERCORSO MOB

            List<Vector2f> percorso = new List<Vector2f>()
            {
                new Vector2f(50, 600),
                new Vector2f(450, 600),
                new Vector2f(450, 350),
                new Vector2f(750, 350),
                new Vector2f(750, 150),
                new Vector2f(570, 150)
            };

            //SLOT TORRI

            List<SlotTorre> slots = new List<SlotTorre>();

            Vector2f[] posizioniSlot =
            {
                new Vector2f(200, 560),
                new Vector2f(350, 560),

                new Vector2f(490, 500),
                new Vector2f(490, 400),

                new Vector2f(600, 390),
                new Vector2f(700, 390),

                new Vector2f(790, 280),
                new Vector2f(700, 110)
            };

            foreach (var p in posizioniSlot)
            {
                SlotTorre slot = new SlotTorre();

                slot.shape = new CircleShape(18);
                slot.shape.Position = p;
                slot.shape.FillColor = new Color(80, 80, 80);
                slot.occupato = false;

                slots.Add(slot);
            }

            // MENU TORRE

            bool menuTorreAperto = false;
            int slotSelezionato = -1;

            RectangleShape menuBox = new RectangleShape(new Vector2f(220, 160));
            menuBox.Position = new Vector2f(720, 500);
            menuBox.FillColor = new Color(40, 40, 40);

            Text titoloMenu = new Text(font, "SCEGLI TORRE", 22);
            titoloMenu.Position = new Vector2f(740, 510);

            Text torreBaseText = new Text(font,"1) Torre Base - 100$", 20);

            torreBaseText.Position = new Vector2f(740, 560);

            Text torreSniperText = new Text(font,"2) Sniper - 200$", 20);

            torreSniperText.Position = new Vector2f(740, 610);

            List<Nemico> nemici = new List<Nemico>();
            List<Torre> torri = new List<Torre>();

            Clock spawnClock = new Clock();
            Clock deltaClock = new Clock();

            while (finestra.IsOpen)
            {
                finestra.DispatchEvents();

                Vector2i mousePos = Mouse.GetPosition(finestra);
                Vector2f mouse = new Vector2f(mousePos.X, mousePos.Y);

                if (Mouse.IsButtonPressed(Mouse.Button.Left))
                {
                    //MENU INIZIALE
                    if (!giocoAvviato && start.GetGlobalBounds().Contains(mouse))
                    {
                        giocoAvviato = true;
                        spawnClock.Restart();
                    }

                    if (!giocoAvviato && exit.GetGlobalBounds().Contains(mouse))
                    {
                        finestra.Close();
                    }

                    //CLICK SLOT
                    if (giocoAvviato)
                    {
                        for (int i = 0; i < slots.Count; i++)
                        {
                            if (!slots[i].occupato && slots[i].shape.GetGlobalBounds().Contains(mouse))
                            {
                                menuTorreAperto = true;
                                slotSelezionato = i;
                            }
                        }

                        //TORRE BASE
                        if (menuTorreAperto && torreBaseText.GetGlobalBounds().Contains(mouse))
                        {
                            if (soldi >= 100)
                            {
                                Torre t = new Torre();

                                t.shape = new CircleShape(20);
                                t.shape.FillColor = Color.Blue;

                                t.shape.Position = slots[slotSelezionato].shape.Position;

                                t.range = 140f;
                                t.danno = 10;
                                t.cooldown = 0.8f;
                                t.timer = 0f;
                                t.costo = 100;

                                torri.Add(t);

                                soldi -= 100;

                                SlotTorre s = slots[slotSelezionato];
                                s.occupato = true;
                                slots[slotSelezionato] = s;

                                menuTorreAperto = false;
                            }
                        }

                        //TORRE SNIPER
                        if (menuTorreAperto && torreSniperText.GetGlobalBounds().Contains(mouse))
                        {
                            if (soldi >= 200)
                            {
                                Torre t = new Torre();

                                t.shape = new CircleShape(20);
                                t.shape.FillColor = Color.Magenta;

                                t.shape.Position = slots[slotSelezionato].shape.Position;

                                t.range = 260f;
                                t.danno = 30;
                                t.cooldown = 1.8f;
                                t.timer = 0f;
                                t.costo = 200;

                                torri.Add(t);

                                soldi -= 200;

                                SlotTorre s = slots[slotSelezionato];
                                s.occupato = true;
                                slots[slotSelezionato] = s;

                                menuTorreAperto = false;
                            }
                        }
                    }
                }

                float dt = deltaClock.Restart().AsSeconds();

                if (giocoAvviato)
                {
                    soldiText.DisplayedString = "Soldi: " + soldi;

                    //SPAWN
                    if (spawnClock.ElapsedTime.AsSeconds() >= 3f)
                    {
                        Nemico n = new Nemico();

                        n.shape = new RectangleShape(new Vector2f(20, 20));
                        n.shape.FillColor = Color.Red;
                        n.shape.Position = percorso[0];

                        n.velocita = 60f;
                        n.targetIndex = 1;
                        n.arrivato = false;
                        n.vita = 100;

                        nemici.Add(n);

                        spawnClock.Restart();
                    }

                    //MOVIMENTO MOB
                    for (int i = 0; i < nemici.Count; i++)
                    {
                        Nemico n = nemici[i];

                        if (!n.arrivato)
                        {
                            Vector2f target = percorso[n.targetIndex];
                            Vector2f pos = n.shape.Position;

                            Vector2f direzione = target - pos;

                            float lunghezza = (float)Math.Sqrt(direzione.X * direzione.X + direzione.Y * direzione.Y);

                            if (lunghezza > 0)
                                direzione /= lunghezza;

                            n.shape.Position += direzione * n.velocita * dt;

                            if (lunghezza < 5f)
                            {
                                n.targetIndex++;

                                if (n.targetIndex >= percorso.Count)
                                {
                                    n.arrivato = true;
                                }
                            }
                        }

                        nemici[i] = n;
                    }

                    //ATTACCO TORRI
                    for (int t = 0; t < torri.Count; t++)
                    {
                        Torre torre = torri[t];

                        torre.timer += dt;

                        if (torre.timer >= torre.cooldown)
                        {
                            for (int n = 0; n < nemici.Count; n++)
                            {
                                Nemico nemico = nemici[n];

                                Vector2f diff = nemico.shape.Position - torre.shape.Position;

                                float distanza = (float)Math.Sqrt(diff.X * diff.X + diff.Y * diff.Y);

                                if (distanza <= torre.range)
                                {
                                    nemico.vita -= torre.danno;

                                    torre.timer = 0f;

                                    nemici[n] = nemico;

                                    break;
                                }
                            }
                        }

                        torri[t] = torre;
                    }

                    //RIMOZIONE NEMICI MORTI
                    for (int i = nemici.Count - 1; i >= 0; i--)
                    {
                        if (nemici[i].vita <= 0)
                        {
                            soldi += 20;
                            nemici.RemoveAt(i);
                        }
                    }
                }

                finestra.Clear(new Color(30, 30, 30));

                if (!giocoAvviato)
                {
                    finestra.Draw(titolo);
                    finestra.Draw(start);
                    finestra.Draw(exit);
                }
                else
                {
                    //STRADE
                    foreach (var s in strade)
                        finestra.Draw(s);

                    //SLOT TORRI
                    foreach (var slot in slots)
                        finestra.Draw(slot.shape);

                    //TORRI
                    foreach (var t in torri)
                        finestra.Draw(t.shape);

                    //MOB
                    foreach (var n in nemici)
                        finestra.Draw(n.shape);

                    //SOLDI
                    finestra.Draw(soldiText);

                    //MENU TORRE
                    if (menuTorreAperto)
                    {
                        finestra.Draw(menuBox);
                        finestra.Draw(titoloMenu);
                        finestra.Draw(torreBaseText);
                        finestra.Draw(torreSniperText);
                    }
                }

                finestra.Display();
            }
        }
    }
}