using System;
using System.Collections.Generic;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;

namespace HLTStudio.Games.Gameplays.Enemies.Ordinaries
{
	public class Enemy_ジーマ : EnemyBase
	{
		private readonly int GemValue;
		private const double CHARA_R = 12.0;

		private readonly double Speed;
		private readonly bool Large;
		private readonly int TravelSign;
		private readonly APicture Picture;
		private double Rot;

		// 右、下、左、上。辺は壁を右側に保つ向きで定義し、反時計回りでは逆順に辿る。
		private static readonly I2Point[] Directions = new I2Point[]
		{
			new I2Point(1, 0),
			new I2Point(0, 1),
			new I2Point(-1, 0),
			new I2Point(0, -1),
		};

		private struct Edge
		{
			public I2Point Tile;
			public int Direction;

			public Edge(I2Point tile, int direction)
			{
				this.Tile = tile;
				this.Direction = direction;
			}
		}

		private bool Attached;
		private Edge CurrentEdge;
		private Edge NextEdge;
		private D2Point LineStart;
		private D2Point LineEnd;
		private double LineLength;
		private double Progress;
		private bool RoundingCorner;
		private double FallSpeed;

		public Enemy_ジーマ(double x, double y, bool fast, bool highHP)
			: this(x, y, fast, highHP, false)
		{ }

		public Enemy_ジーマ(double x, double y, bool fast, bool highHP, bool large, int largePictureIndex = 0, bool counterclockwise = false)
			: base(x, y, large ? 40 : highHP ? 10 : 2, 1, false)
		{
			this.GemValue = large ? 1000 : 100 + (fast ? 50 : 0) + (highHP ? 200 : 0);
			this.Large = large;
			this.TravelSign = counterclockwise ? -1 : 1;
			this.LargeTravelSign = this.TravelSign;
			this.Speed = large ? 0.5 : fast ? 3.0 : 1.0;
			this.Picture = large ? Pictures.Enemy_ジーマ大型[largePictureIndex] : Pictures.Enemy_ジーマ[(fast ? 2 : 0) + (highHP ? 1 : 0)];
		}

		public override int GetGemValue()
		{
			return this.GemValue;
		}

		protected override IEnumerable<bool> E_Draw()
		{
			if (this.Large)
			{
				foreach (bool frame in this.E_DrawLarge())
					yield return frame;

				yield break;
			}

			for (; ; )
			{
				if (!this.Attached)
				{
					this.Attached = this.TryAttach();

					if (!this.Attached)
					{
						this.FallSpeed = Math.Min(this.FallSpeed + APConsts.PLAYER_GRAVITY, APConsts.PLAYER_FALL_SPEED_MAX);
						this.Y += this.FallSpeed;

						if (APGame.I.Field.H + CHARA_R < this.Y)
							yield break;
					}
				}
				if (this.Attached)
					this.Move();

				if (!APCommon.IsOutOfCamera(new D2Point(this.X, this.Y), CHARA_R))
				{
					// 画像の透明な余白を含めた原寸で描画すると、本体が当たり判定と一致する。
					DD.SetRotate(this.Rot);
					DD.Draw(this.Picture, new D2Point(this.X - APGame.I.Camera.X, this.Y - APGame.I.Camera.Y));
				}
				this.Crash = ACrash.CreateCircle(new D2Point(this.X, this.Y), CHARA_R);

				yield return true;
			}
		}

		private static bool IsWall(I2Point tile)
		{
			return APGame.I.Field.GetTile(tile).IsWall();
		}

		private static I2Point GetOutside(int direction)
		{
			I2Point move = Directions[direction];
			return new I2Point(move.Y, -move.X);
		}

		private static bool IsExposed(Edge edge)
		{
			return IsWall(edge.Tile) && !IsWall(edge.Tile + GetOutside(edge.Direction));
		}

		private static Edge GetNextEdge(Edge edge)
		{
			I2Point ahead = edge.Tile + Directions[edge.Direction];
			I2Point outsideAhead = ahead + GetOutside(edge.Direction);

			if (IsWall(outsideAhead)) // 入り隅：前方の壁へ左折する。
				return new Edge(outsideAhead, (edge.Direction + 3) % 4);

			if (IsWall(ahead)) // 同じ面を直進する。
				return new Edge(ahead, edge.Direction);

			// 出隅：今のタイルの次の面へ右折する。
			return new Edge(edge.Tile, (edge.Direction + 1) % 4);
		}

		private static Edge GetPreviousEdge(Edge edge)
		{
			Edge[] candidates = new Edge[]
			{
				new Edge(edge.Tile, (edge.Direction + 3) % 4),
				new Edge(edge.Tile - Directions[edge.Direction], edge.Direction),
				new Edge(edge.Tile + GetOutside(edge.Direction) - Directions[edge.Direction], (edge.Direction + 1) % 4),
			};

			foreach (Edge candidate in candidates)
			{
				if (!IsExposed(candidate))
					continue;

				Edge next = GetNextEdge(candidate);

				if (next.Tile.IsSame(edge.Tile) && next.Direction == edge.Direction)
					return candidate;
			}
			throw new InvalidOperationException("地形の外周が繋がっていません。");
		}

		private static D2Point GetVertex(Edge edge, bool end)
		{
			I2Point vertex = edge.Tile;

			switch (edge.Direction)
			{
				case 0: break;
				case 1: vertex.X++; break;
				case 2: vertex.X++; vertex.Y++; break;
				case 3: vertex.Y++; break;
			}
			if (end)
				vertex += Directions[edge.Direction];

			return new D2Point(vertex.X * APConsts.TILE_W, vertex.Y * APConsts.TILE_H);
		}

		private static void GetLine(Edge edge, out D2Point start, out D2Point end)
		{
			Edge previous = GetPreviousEdge(edge);
			Edge next = GetNextEdge(edge);
			D2Point outside = GetOutside(edge.Direction).ToD2Point() * CHARA_R;

			start = GetVertex(edge, false) + outside;
			end = GetVertex(edge, true) + outside;

			// 入り隅では二つの面から半径分離れた交点まで直線を短くする。
			if (edge.Direction == (previous.Direction + 3) % 4)
				start += GetOutside(previous.Direction).ToD2Point() * CHARA_R;

			if (next.Direction == (edge.Direction + 3) % 4)
				end += GetOutside(next.Direction).ToD2Point() * CHARA_R;
		}

		private void SetEdge(Edge edge)
		{
			this.CurrentEdge = edge;
			this.NextEdge = this.TravelSign == 1 ? GetNextEdge(edge) : GetPreviousEdge(edge);
			GetLine(edge, out this.LineStart, out this.LineEnd);
			this.LineLength = this.LineStart.GetDistance(this.LineEnd);
			this.Progress = 0.0;
			this.RoundingCorner = false;
		}

		private bool TryAttach()
		{
			I2Point center = APCommon.ToTablePoint(new D2Point(this.X, this.Y));
			double bestDistance = APConsts.TILE_H;
			Edge bestEdge = default(Edge);
			double bestProgress = 0.0;
			bool found = false;

			for (int x = center.X - 1; x <= center.X + 1; x++)
			{
				for (int y = center.Y - 1; y <= center.Y + 1; y++)
				{
					if (!IsWall(new I2Point(x, y)))
						continue;

					for (int direction = 0; direction < 4; direction++)
					{
						Edge edge = new Edge(new I2Point(x, y), direction);

						if (!IsExposed(edge))
							continue;

						D2Point start;
						D2Point end;
						GetLine(edge, out start, out end);
						double length = start.GetDistance(end);
						I2Point move = Directions[direction];
						double progress = (this.X - start.X) * move.X + (this.Y - start.Y) * move.Y;
						progress = Math.Max(0.0, Math.Min(length, progress));
						D2Point point = start + move.ToD2Point() * progress;
						double distance = point.GetDistance(new D2Point(this.X, this.Y));

						if (distance < bestDistance)
						{
							bestDistance = distance;
							bestEdge = edge;
							bestProgress = progress;
							found = true;
						}
					}
				}
			}
			if (found)
			{
				this.SetEdge(bestEdge);
				this.Progress = this.TravelSign == 1 ? bestProgress : this.LineLength - bestProgress;
				D2Point point = this.LineStart + Directions[bestEdge.Direction].ToD2Point() * bestProgress;
				this.X = point.X;
				this.Y = point.Y;
			}
			return found;
		}

		private void Move()
		{
			double remaining = this.Speed;

			while (0.0 < remaining)
			{
				double length = this.RoundingCorner ? CHARA_R * Math.PI / 2.0 : this.LineLength;
				double step = Math.Min(remaining, length - this.Progress);
				this.Progress += step;
				remaining -= step;

				D2Point point;

				if (this.RoundingCorner)
				{
					I2Point outside = GetOutside(this.CurrentEdge.Direction);
					double angle = Math.Atan2(outside.Y, outside.X) + this.Progress / CHARA_R * this.TravelSign;
					point = GetVertex(this.CurrentEdge, this.TravelSign == 1) + new D2Point(Math.Cos(angle), Math.Sin(angle)) * CHARA_R;
				}
				else
				{
					double progress = this.TravelSign == 1 ? this.Progress : this.LineLength - this.Progress;
					point = this.LineStart + Directions[this.CurrentEdge.Direction].ToD2Point() * progress;
				}
				this.X = point.X;
				this.Y = point.Y;

				if (length <= this.Progress)
				{
					if (!this.RoundingCorner && this.NextEdge.Direction == (this.CurrentEdge.Direction + this.TravelSign + 4) % 4)
					{
						// 出隅は四分円で回り込み、円が壁にめり込まないようにする。
						this.RoundingCorner = true;
						this.Progress = 0.0;
					}
					else
					{
						this.SetEdge(this.NextEdge);
					}
				}
			}
			// 転がる向きも経路の進行方向に合わせる。
			this.Rot = (this.Rot + this.Speed / CHARA_R * this.TravelSign) % (Math.PI * 2.0);
		}
		private const double LARGE_R = CHARA_R * 3.0;
		private D2Point LargeNormal;
		private int LargeTravelSign;

		private double GetNearestWall(D2Point point, out D2Point wallPoint)
		{
			I2Point center = APCommon.ToTablePoint(point);
			int range = (int)Math.Ceiling(LARGE_R / Math.Min(APConsts.TILE_W, APConsts.TILE_H)) + 1;
			double bestDistance = double.MaxValue;
			wallPoint = default(D2Point);

			for (int x = center.X - range; x <= center.X + range; x++)
			{
				for (int y = center.Y - range; y <= center.Y + range; y++)
				{
					if (!IsWall(new I2Point(x, y)))
						continue;

					D2Point nearest = new D2Point(
						Math.Max(x * APConsts.TILE_W, Math.Min((x + 1) * APConsts.TILE_W, point.X)),
						Math.Max(y * APConsts.TILE_H, Math.Min((y + 1) * APConsts.TILE_H, point.Y))
						);
					double distance = point.GetDistance(nearest);

					if (distance < bestDistance)
					{
						bestDistance = distance;
						wallPoint = nearest;
					}
				}
			}
			return bestDistance;
		}

		private bool TryPlaceLarge(D2Point point, out D2Point placed, out D2Point normal)
		{
			placed = point;
			normal = default(D2Point);
			bool blocked = false;

			// 大型はタイルより半径が大きいため、タイル単位の角処理を使わず
			// 実際の円と地形の距離から壁面に沿った位置を求める。
			for (int attempt = 0; attempt < 8; attempt++)
			{
				D2Point wallPoint;
				double distance = this.GetNearestWall(placed, out wallPoint);

				if (distance < 0.000001 || LARGE_R + APConsts.TILE_H < distance)
					return false;

				D2Point outside = (placed - wallPoint) / distance;

				if (LARGE_R - 0.000001 <= distance)
				{
					placed = wallPoint + outside * LARGE_R;

					D2Point checkPoint;
					if (this.GetNearestWall(placed, out checkPoint) < LARGE_R - 0.000001)
						continue;

					if (!blocked)
						normal = outside;

					return true;
				}

				placed = wallPoint + outside * LARGE_R;
				normal = outside;
				blocked = true;
			}
			return false;
		}

		private IEnumerable<bool> E_DrawLarge()
		{
			for (; ; )
			{
				if (!this.Attached)
				{
					D2Point placed;
					D2Point normal;

					if (this.TryPlaceLarge(new D2Point(this.X, this.Y), out placed, out normal))
					{
						this.X = placed.X;
						this.Y = placed.Y;
						this.LargeNormal = normal;
						this.Attached = true;
					}
					else
					{
						this.FallSpeed = Math.Min(this.FallSpeed + APConsts.PLAYER_GRAVITY, APConsts.PLAYER_FALL_SPEED_MAX);
						this.Y += this.FallSpeed;

						if (APGame.I.Field.H + LARGE_R < this.Y)
							yield break;
					}
				}
				if (this.Attached)
				{
					D2Point move = new D2Point(-this.LargeNormal.Y, this.LargeNormal.X) * (this.Speed * this.LargeTravelSign);
					D2Point placed;
					D2Point normal;

					if (this.TryPlaceLarge(new D2Point(this.X, this.Y) + move, out placed, out normal))
					{
						double distance = new D2Point(this.X, this.Y).GetDistance(placed);
						this.Rot = (this.Rot + distance / LARGE_R * this.LargeTravelSign) % (Math.PI * 2.0);
						this.X = placed.X;
						this.Y = placed.Y;
						this.LargeNormal = normal;
					}
					else
					{
						// 身体が入らない狭い地形では、めり込まずに引き返す。
						this.LargeTravelSign = -this.LargeTravelSign;
					}
				}

				if (!APCommon.IsOutOfCamera(new D2Point(this.X, this.Y), LARGE_R))
				{
					// 画像の透明な余白を含めた原寸で描画すると、本体が当たり判定と一致する。
					DD.SetRotate(this.Rot);
					DD.Draw(this.Picture, new D2Point(this.X - APGame.I.Camera.X, this.Y - APGame.I.Camera.Y));
				}
				this.Crash = ACrash.CreateCircle(new D2Point(this.X, this.Y), LARGE_R);

				yield return true;
			}
		}

	}
}
