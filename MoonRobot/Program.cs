namespace MyProgram
{
    internal class Program
    {
        public static int n, x, y;
        public enum Direction { North, East, South, West }
        public static Direction CurrentDirection;

        public static void MoveForward()
        {
            if (CurrentDirection == Direction.North && y < n) y++;
            else if (CurrentDirection == Direction.East && x < n) x++;
            else if (CurrentDirection == Direction.South && y > 1) y--;
            else if (CurrentDirection == Direction.West && x > 1) x--;
            else Console.WriteLine("Move blocked! Robot cannot move outside the grid.");
        }

        public static void TurnLeft()
        {
            if (CurrentDirection == Direction.North)
                CurrentDirection = Direction.West;
            else if (CurrentDirection == Direction.East)
                CurrentDirection = Direction.North;
            else if (CurrentDirection == Direction.South)
                CurrentDirection = Direction.East;
            else if (CurrentDirection == Direction.West)
                CurrentDirection = Direction.South;
        }

        public static void TurnRight()
        {
            if (CurrentDirection == Direction.North)
                CurrentDirection = Direction.East;
            else if (CurrentDirection == Direction.East)
                CurrentDirection = Direction.South;
            else if (CurrentDirection == Direction.South)
                CurrentDirection = Direction.West;
            else if (CurrentDirection == Direction.West)
                CurrentDirection = Direction.North;
        }

        public static void Main(string[] args)
        {
            // Initialize grid size
            Console.WriteLine("Enter grid size (N, 2 ≤ N ≤ 100):");
            while (!int.TryParse(Console.ReadLine(), out n) || n < 2 || n > 100)
            {
                Console.WriteLine("Invalid size. Enter a number between 2 and 100:");
            }

            // Place the robot
            Console.WriteLine("Place the robot (format: PLACE X Y D [NORTH, EAST, SOUTH, WEST]):");
            string[] input;
            while (true)
            {
                input = Console.ReadLine()?.Split();
                if (input != null && input.Length == 4 &&
                    input[0].ToUpper() == "PLACE" &&
                    int.TryParse(input[1], out x) && int.TryParse(input[2], out y) &&
                    Enum.TryParse(input[3], true, out CurrentDirection) &&
                    x >= 1 && x <= n && y >= 1 && y <= n)
                {
                    break;
                }
                Console.WriteLine("Invalid input. Format: PLACE X Y D [NORTH, EAST, SOUTH, WEST].");
            }

            // Robot commands
            Console.WriteLine("Robot placed successfully! Enter commands: LEFT, RIGHT, MOVE, EXIT");
            while (true)
            {
                string command = Console.ReadLine()?.ToUpper();
                if (command == "EXIT") break;

                switch (command)
                {
                    case "LEFT":
                        TurnLeft();
                        break;
                    case "RIGHT":
                        TurnRight();
                        break;
                    case "MOVE":
                        MoveForward();
                        break;
                    default:
                        Console.WriteLine("Invalid command. Use LEFT, RIGHT, MOVE, or EXIT.");
                        continue;
                }

                Console.WriteLine($"Robot is at ({x}, {y}) facing {CurrentDirection}.");
            }

            Console.WriteLine("Simulation ended.");
        }
    }
}