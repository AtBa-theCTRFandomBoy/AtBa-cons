"""Small metadata helper for the AtBa 2.5D platformer project."""

GAME_NAME = "AtBa Platformer Game (2.5D)"
ENGINE = "Unity"


def describe_game() -> str:
    """Return a short description of the game project."""
    return f"{GAME_NAME} — a side-view 2.5D platformer built with {ENGINE}."


if __name__ == "__main__":
    print(describe_game())
