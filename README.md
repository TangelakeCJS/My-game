# My-game
<!DOCTYPE html>
<html>
<head>
  <title>My Games</title>
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <style>
    body {
      margin: 0;
      font-family: Arial, sans-serif;
      background: linear-gradient(135deg, #10152b, #263b64);
      color: white;
      text-align: center;
      min-height: 100vh;
      display: flex;
      flex-direction: column;
      justify-content: center;
      align-items: center;
    }

    h1 {
      font-size: 38px;
    }

    p {
      color: #cbd5e1;
    }

    .game-btn {
      display: block;
      width: 230px;
      padding: 18px;
      margin: 15px;
      border-radius: 12px;
      text-decoration: none;
      color: white;
      font-size: 20px;
      font-weight: bold;
      transition: 0.2s;
    }

    .clicker {
      background: #16a34a;
    }

    .racing {
      background: #dc2626;
    }

    .game-btn:hover {
      transform: scale(1.06);
    }
  </style>
</head>

<body>

  <h1>🏆 MY GAMES</h1>
  <p>Choose your game!</p>

  <a class="game-btn clicker" href="index.html">
    🖱️ CLICKER GAME
  </a>

  <a class="game-btn racing" href="racing.html">
    🏎️ F1 RACING GAME
  </a>

</body>
</html>
