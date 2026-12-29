"""Match fixed X3 armor components belonging to the active player."""
import movie_scene_armor as armor


FOLLOWER = 'XSharp.Engine.Players.X3ArmorFollower'
measurements = armor.measurements


def include_followers(actors, player):
    return armor.include_followers(actors, player, 'X3', FOLLOWER)
