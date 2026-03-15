<?php

$username = "pippo";
$password = "antani";

// Check if the form is submitted
if ($_SERVER["REQUEST_METHOD"] == "POST")
{
    $usr = $_POST['username'];
    $pwd = $_POST['password'];
	
	echo nl2br("Utente:".$usr."\nPassword:".$pwd."\n");
	
    if ($usr === $username && $pwd === $password)
	{
        echo nl2br("<h2>\nLogin riuscito come " . htmlspecialchars($usr) . " !\n</h2>");
		echo '<form action="server.php" method="post">';
        echo '<input type="submit" value="Vai...">';
		echo '</form>';
    }
	else
	{
        echo "Utente non riconosciuto o password errata.";
    }
}
?>
