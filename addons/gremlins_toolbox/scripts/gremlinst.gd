extends Node
#Gremlins toolbox global script

var notif_to_display : bool = false
var notif_title : String
var notif_content : String

var achievement_to_display : bool = false
var achievement_title : String
var achievement_content : String
var achievement_img : Texture2D

func display_notif(title : String, content : String):
	notif_title = title
	notif_content = content
	notif_to_display = true

func display_achievement(title : String, content : String, img : Texture2D):
	achievement_title = title
	achievement_content = content
	achievement_img = img
	achievement_to_display = true
