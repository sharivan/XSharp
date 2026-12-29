"""Match fixed X2 armor components belonging to the active player."""
import movie_scene_armor as armor


FOLLOWER = 'XSharp.Engine.Players.X2ArmorFollower'
measurements = armor.measurements


def include_followers(actors, player):
    return armor.include_followers(actors, player, 'X2', FOLLOWER)
