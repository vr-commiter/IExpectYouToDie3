using System.Threading;
using TrueGearSDK;
using System.Linq;


namespace MyTrueGear
{
    public class TrueGearMod
    {
        public static int shakeDur = 400;
        public static int shakeAmount = 0;
        private static TrueGearPlayer _player = null;

        private static ManualResetEvent pauseMRE = new ManualResetEvent(true);
        private static ManualResetEvent coughMRE = new ManualResetEvent(false);
        private static ManualResetEvent shakeMRE = new ManualResetEvent(false);


        public void Cough()
        {
            while(true)
            {
                coughMRE.WaitOne();
                pauseMRE.WaitOne();
                _player.SendPlay("Cough");
                Thread.Sleep(1000);
            }            
        }

        public void Shake()
        {
            while (true)
            {
                shakeMRE.WaitOne();
                if (shakeAmount > 0)
                {
                    _player.SendPlay("Shake");
                }
                else
                {
                    StopShake();
                }
                shakeAmount--;
                Thread.Sleep(shakeDur);
            }
        }

        public TrueGearMod() 
        {
            _player = new TrueGearPlayer("2296380","I Expect You To Die 3");
            //_player.PreSeekEffect("DefaultDamage");
            _player.Start();
            new Thread(new ThreadStart(this.Cough)).Start();
            new Thread(new ThreadStart(this.Shake)).Start();
        }    


        public void Play(string Event)
        { 
            _player.SendPlay(Event);
        }

        
        //public void PlayAngle(string tmpEvent, float tmpAngle, float tmpVertical)
        //{
        //    try
        //    {
        //        float angle = (tmpAngle - 22.5f) > 0f ? tmpAngle - 22.5f : 360f - tmpAngle;
        //        int horCount = (int)(angle / 45) + 1;

        //        int verCount = tmpVertical > 0.1f ? -4 : tmpVertical < -0.5f ? 8 : 0;


        //        EffectObject oriObject = _player.FindEffectByUuid(tmpEvent);

        //        TrueGearSDK.SimpleJSON.JSONObject jsonObject = (TrueGearSDK.SimpleJSON.JSONObject)oriObject.ToJsonObject().Clone();

        //        EffectObject rootObject = EffectObject.ToObject(jsonObject);


        //        foreach (TrackObject track in rootObject.trackList)
        //        {
        //            if (track.action_type == ActionType.Shake)
        //            {
        //                for (int i = 0; i < track.index.Length; i++)
        //                {
        //                    if (verCount != 0)
        //                    {
        //                        track.index[i] += verCount;
        //                    }
        //                    if (horCount < 8)
        //                    {
        //                        if (track.index[i] < 50)
        //                        {
        //                            int remainder = track.index[i] % 4;
        //                            if (horCount <= remainder)
        //                            {
        //                                track.index[i] = track.index[i] - horCount;
        //                            }
        //                            else if (horCount <= (remainder + 4))
        //                            {
        //                                var num1 = horCount - remainder;
        //                                track.index[i] = track.index[i] - remainder + 99 + num1;
        //                            }
        //                            else
        //                            {
        //                                track.index[i] = track.index[i] + 2;
        //                            }
        //                        }
        //                        else
        //                        {
        //                            int remainder = 3 - (track.index[i] % 4);
        //                            if (horCount <= remainder)
        //                            {
        //                                track.index[i] = track.index[i] + horCount;
        //                            }
        //                            else if (horCount <= (remainder + 4))
        //                            {
        //                                var num1 = horCount - remainder;
        //                                track.index[i] = track.index[i] + remainder - 99 - num1;
        //                            }
        //                            else
        //                            {
        //                                track.index[i] = track.index[i] - 2;
        //                            }
        //                        }
        //                    }
        //                }
        //                if (track.index != null)
        //                {
        //                    track.index = track.index.Where(i => !(i < 0 || (i > 19 && i < 100) || i > 119)).ToArray();
        //                }
        //            }
        //            else if (track.action_type == ActionType.Electrical)
        //            {
        //                for (int i = 0; i < track.index.Length; i++)
        //                {
        //                    if (horCount <= 4)
        //                    {
        //                        track.index[i] = 0;
        //                    }
        //                    else
        //                    {
        //                        track.index[i] = 100;
        //                    }
        //                    if (horCount == 1 || horCount == 8 || horCount == 4 || horCount == 5)
        //                    {
        //                        track.index = new int[2] { 0, 100 };
        //                    }

        //                }
        //            }
        //        }
        //        _player.SendPlayEffectByContent(rootObject);
        //    }
        //    catch (System.Exception ex)
        //    {
        //        _player.SendPlay(tmpEvent);
        //        Plugin.Log.LogError(ex);
        //    }
        //}



        public void StartCough()
        {
            coughMRE.Set();
        }

        public void StopCough()
        {
            coughMRE.Reset();
        }

        public void Unpause()
        {
            pauseMRE.Set();
        }

        public void Pause()
        {
            pauseMRE.Reset();
        }

        public void StartShake(int time)
        {
            shakeAmount = time / shakeDur;
            shakeMRE.Set();
        }

        public void StopShake()
        {
            shakeMRE.Reset();
        }

    }
}
