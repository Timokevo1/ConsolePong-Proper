using System;
using UnityEngine;

public class ConsolePong : MonoBehaviour
{

    public int playerScorePercentChance = 50;
    public int computerScorePercentChance = 50;
    private int playerScore, computerScore;
    private bool firstShot, ballTowardsPlayer, ballTowardsComputer;
    public void Start()
    {
        print("Lets Play Pong");

        print("The ball is in play; who does it go to first?");
        print("Press P if you want it, or C if you want the computer to have it");

    }

    public void Update()
    {
        if (firstShot == false)
        {
            if (Input.GetKeyDown(KeyCode.P))

            {
                print("Ball goes towards the player");
                firstShot = true;
                BallTowardsPlayer();
            }

            else if (Input.GetKeyDown(KeyCode.C))
            {
                print("Ball goes towards the computer");
                firstShot = true;
                BallTowardsComputer();
            }
        }

        if (ballTowardsPlayer && Input.GetKeyDown(KeyCode.Space))
        {
            BallTowardsPlayer();
            ballTowardsPlayer = false;
        }

        if (ballTowardsComputer && Input.GetKeyDown(KeyCode.Space))
        {
            BallTowardsComputer();
            ballTowardsComputer = false;
        }

    }

    void BallTowardsPlayer()
    {
        int scoreChance = UnityEngine.Random.Range(0, 101);
        if (scoreChance < computerScorePercentChance)
        {
            computerScore++;
            print($"Computer scores a point. Score is {playerScore} to {computerScore}");

            if (computerScore >=5 )
            {
                GameOverComputerWins();
                return;
            }
        }
        else
        {
            ballTowardsComputer = true;
            print("Player blocks ball, ball goes back to computer");
        }

        ballTowardsComputer = true;
        print("Ball is going back towards computer");
    }

    void BallTowardsComputer()
    {
        int scoreChance = UnityEngine.Random.Range(0, 101);
        if (scoreChance < playerScorePercentChance)
        {
            playerScore++;
            print($"Player scores a point. Score is {playerScore} to {computerScore}");

            if (playerScore >= 5)
            {
                GameOverPlayerWins();
                return;
            }

        }

        else
        {
            print("Computer blocks ball, ball goes back to player");
        }

        ballTowardsPlayer = true;
        print("Ball is going back towards player, press space try block");
    }

    void GameOverPlayerWins()
    {
        print("Player wins the game!");
    }

    void GameOverComputerWins()
    {
        print("Computer wins the game!");
    }
}

