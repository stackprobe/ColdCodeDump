using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Commons;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;

namespace HLTStudio.Games.Gameplays
{
	public static class Effects
	{
		// memo: Once, Delay, Keep は DD にあるよ。

		// ポーズ中の専用メニュー全体に、きらきらした光が上昇する。
		// ワールド座標・カメラ・プレイヤーには依存しない。
		public static IEnumerable<bool> HealingPotion()
		{
			const int duration = 72;
			for (int frame = 0; frame < duration; frame++)
			{
				for (int index = 0; index < 36; index++)
				{
					int age = frame - index % 6 * 4;
					if (age < 0 || age >= 48)
						continue;
					double x = 24 + (index * 137 % (GameConfig.ScreenSize.W - 48));
					double y = 72 + (index * 83 % (GameConfig.ScreenSize.H - 96)) - age * 2.4;
					double alpha = Math.Sin(Math.PI * age / 48.0) * 0.8;
					double radius = (4 + index % 4) * (0.7 + 0.3 * Math.Sin(age * 0.4 + index));
					DrawStar(x, y, radius, 4, 0.18, 0, new D3Color(0.6, 1.0, 0.75), alpha);
					DrawStar(x, y, radius * 0.45, 4, 0.18, 0, new D3Color(1.0, 1.0, 0.85), alpha);
				}
				yield return true;
			}
		}

		public static IEnumerable<bool> Explode(double x, double y, double scale)
		{
			foreach (AScene scene in AScene.Create(15))
			{
				//DD.SetAlpha(0.7);
				DD.SetAlpha(0.4);
				DD.SetBright(new D3Color(1.0, 0.75, 0.5));
				DD.SetZoom(scale * scene.Rate);
				DD.Draw(Pictures.WhiteCircle, new D2Point(x - APGame.I.Camera.X, y - APGame.I.Camera.Y));

				yield return true;
			}
		}

		public static IEnumerable<bool> PlayerDamaged(double x, double y)
		{
			const double scale = 3.0;

			for (int frame = 0; frame < 28; frame++)
			{
				double screenX = x - APGame.I.Camera.X;
				double screenY = y - APGame.I.Camera.Y;

				// 被弾直後は赤・黄・白の鋭い閃光を重ねる。
				if (frame < 10)
				{
					double rate = frame / 9.0;
					double radius = scale * 46.0 * (frame < 3 ? 0.65 + frame * 0.175 : 1.0 - (frame - 2) * 0.065);
					double alpha = 1.0 - rate * rate;

					DrawStar(screenX, screenY, radius, 9, 0.38, -0.2, new D3Color(1.0, 0.15, 0.08), alpha);
					DrawStar(screenX, screenY, radius * 0.77, 9, 0.38, -0.2, new D3Color(1.0, 0.9, 0.15), alpha);
					DrawStar(screenX, screenY, radius * 0.48, 9, 0.48, -0.2, new D3Color(1.0, 1.0, 0.9), alpha);
				}

				// 星は放射状に飛び出し、回転しながら落下して小さく消える。
				for (int index = 0; index < 7; index++)
				{
					double angle = -Math.PI / 2.0 + index * Math.PI * 2.0 / 7.0;
					double speed = 2.5 + (index % 3) * 0.65;
					double distance = scale * (12.0 + speed * frame);
					double starX = screenX + Math.Cos(angle) * distance;
					double starY = screenY + Math.Sin(angle) * distance + scale * (-1.8 * frame + 0.075 * frame * frame);
					double fade = 1.0 - SCommon.ToRange(DD.RateAToB(12.0, 27.0, frame), 0.0, 1.0);
					double radius = scale * (7.0 + (index % 3) * 1.5) * (0.4 + 0.6 * fade);
					double rotation = angle + frame * (index % 2 == 0 ? 0.18 : -0.18);

					DrawStar(starX, starY, radius, 5, 0.44, rotation, new D3Color(1.0, 0.4, 0.05), fade);
					DrawStar(starX, starY, radius * 0.72, 5, 0.44, rotation, new D3Color(1.0, 0.95, 0.3), fade);
				}

				yield return true;
			}
		}

		private static void DrawStar(double x, double y, double radius, int pointCount, double innerRate, double rotation, D3Color color, double alpha)
		{
			D2Point center = new D2Point(x, y);
			double step = Math.PI * 2.0 / pointCount;

			for (int index = 0; index < pointCount; index++)
			{
				double angle = rotation + step * index;
				D2Point before = new D2Point(
					x + Math.Cos(angle - step / 2.0) * radius * innerRate,
					y + Math.Sin(angle - step / 2.0) * radius * innerRate
					);
				D2Point tip = new D2Point(x + Math.Cos(angle) * radius, y + Math.Sin(angle) * radius);
				D2Point after = new D2Point(
					x + Math.Cos(angle + step / 2.0) * radius * innerRate,
					y + Math.Sin(angle + step / 2.0) * radius * innerRate
					);

				DD.SetAlpha(alpha);
				DD.SetBright(color);
				DD.Draw(Pictures.WhiteBox, new P4Poly(center, before, tip, after));
			}
		}

		public static IEnumerable<bool> 空中ジャンプの足場(double x, double y)
		{
			foreach (AScene scene in AScene.Create(10))
			{
				DD.SetAlpha(1.0 - scene.Rate);
				DD.SetBright(new D3Color(0.5, 1.0, 1.0));
				DD.SetZoom(0.5 + 1.0 * scene.Rate);
				DD.Draw(Pictures.WhiteCircle, new D2Point(x - APGame.I.Camera.X, y - APGame.I.Camera.Y));

				yield return true;
			}
		}

		public static IEnumerable<bool> EnemyKilled(double x, double y)
		{
			foreach (APicture picture in Pictures.EnemyKilled)
			{
				for (int c = 0; c < 5; c++)
				{
					DD.SetAlpha(0.8);
					DD.SetZoom(1.5);
					DD.Draw(
						picture,
						new D2Point(
							x - APGame.I.Camera.X,
							y - APGame.I.Camera.Y
							)
						);

					y += 1.0;

					yield return true;
				}
			}
		}
	}
}
