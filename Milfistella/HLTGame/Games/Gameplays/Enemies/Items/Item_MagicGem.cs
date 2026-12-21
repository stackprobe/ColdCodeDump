using System;
using System.Collections.Generic;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;
using HLTStudio.Games.FrontEnds;

namespace HLTStudio.Games.Gameplays.Enemies.Items
{
	public class Item_MagicGem : ItemBase
	{
		private const double GLINT_SCALE = 3.0;
		private static readonly APicture CorePicture = new APicture(@"Items\MagicGem.png");
		private static readonly ASoundEffect PickupSound = new ASoundEffect(@"SoundEffect\light_ririn_bell_wv_[50].wav");

		private Item_MagicGem(double x, double y)
			: base(x, y)
		{ }

		public static void Spawn(double x, double y, int value)
		{
			if (value <= 0)
				return;

			GameStatus status = GameStatus.I;
			status.MagicGem = Math.Min(status.MagicGem, long.MaxValue - value) + value;
			APGame.I.Enemies.Add(new Item_MagicGem(x, y));
		}

		protected override IEnumerable<bool> E_Draw()
		{
			const int waitFrames = 30;
			const double flightSpeed = 13.5;

			for (int frame = 0; frame < waitFrames; frame++)
			{
				this.DrawGem(frame);
				yield return true;
			}

			for (int frame = waitFrames; ; frame++)
			{
				Milfistella player = APGame.I.Player;
				D2Point offset = new D2Point(player.X - this.X, player.Y - this.Y);
				double distance = offset.GetDistanceToOrigin();
				if (distance <= flightSpeed)
				{
					this.X = player.X;
					this.Y = player.Y;
					this.DrawGem(frame);
					PickupSound.Play();
					yield break;
				}

				this.X += offset.X * (flightSpeed / distance);
				this.Y += offset.Y * (flightSpeed / distance);
				this.DrawGem(frame);
				yield return true;
			}
		}

		private void DrawGem(int frame)
		{
			double x = this.X - APGame.I.Camera.X;
			double y = this.Y - APGame.I.Camera.Y;
			DD.SetAlpha(0.5);
			DD.Draw(CorePicture, new D2Point(x, y));

			const double orbitRadius = 16.0 * GLINT_SCALE;
			for (int index = 0; index < 3; index++)
			{
				double angle = index * Math.PI * 2.0 / 3.0 + frame * 0.075;
				double glint = 0.5 + 0.5 * Math.Sin(frame * 0.4 + index * 2.0);
				double starX = x + Math.Cos(angle) * orbitRadius;
				double starY = y + Math.Sin(angle) * orbitRadius;
				double size = 2.0 + glint * 3.0;
				D3Color color = new D3Color(0.78, 0.95, 1.0);
				double alpha = 0.35 + glint * 0.65;

				DrawDiamond(starX, starY, size, 1.0, color, alpha);
				DrawDiamond(starX, starY, 1.0, size, color, alpha);
			}
		}

		private static void DrawDiamond(double x, double y, double halfWidth, double halfHeight, D3Color color, double alpha)
		{
			halfWidth *= GLINT_SCALE;
			halfHeight *= GLINT_SCALE;
			DD.SetAlpha(alpha);
			DD.SetBright(color);
			DD.Draw(Pictures.WhiteBox, new P4Poly(
				new D2Point(x, y - halfHeight),
				new D2Point(x + halfWidth, y),
				new D2Point(x, y + halfHeight),
				new D2Point(x - halfWidth, y)));
		}
	}
}
