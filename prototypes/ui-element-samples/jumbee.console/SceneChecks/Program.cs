using Prototype;
void Check(string name, bool valid) { if (!valid) throw new Exception("FAIL " + name); Console.WriteLine("PASS " + name); }
var square = new Vec[]{new(-1,-1),new(1,-1),new(1,1),new(-1,1)};
Check("PolygonInteriorAndExterior", Scene.Contains(square,new(0,0)) && !Scene.Contains(square,new(1.01,0)) && !Scene.Contains(square,new(-1.01,0)));
var filled=Scene.Fill(square,.25);
Check("FillKeepsOnlyInteriorSamples", filled.Count==64 && filled.All(v => v.X>=-1 && v.X<1 && v.Y>=-1 && v.Y<1));
var rotated=Scene.Rotate(new(2,0),Math.PI/2);
Check("QuarterTurnPreservesLength",Math.Abs(rotated.X)<1e-10 && Math.Abs(rotated.Y-2)<1e-10);
Check("ShapesHaveFillAndOutlinePairs",Scene.Build(0).Length==6 && Scene.Build(0).Take(3).All(v=>v.Filled) && Scene.Build(0).Skip(3).All(v=>!v.Filled));
var spans=Scene.Spans(100,36,2,1); var zoom=Scene.Spans(100,36,2,2);
Check("AspectAndZoomSpans",spans==(40,28.8) && zoom==(20,14.4));
Check("VisibleRuneFallback",Scene.Fallback("café 界 🚀")=="caf? ? ?");
Check("SubmissionOrderScene",Scene.Build(2).Select(v=>v.Color).SequenceEqual(new[]{0,1,2}) && Scene.Build(2)[0].Vertices.Any(v=>v.X < -20));
Console.WriteLine("7 terminal-free scene checks passed; no terminal rendering claimed.");
