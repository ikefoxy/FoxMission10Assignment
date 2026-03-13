function Heading() {
  return (
    <header className="page-header">
      {/* Quick intro so users know what this list is showing. */}
      <h1>Bowling League Directory</h1>
      <p>
        This page lists bowlers from the Bowling League database who are on the
        Marlins and Sharks teams. The table below is loaded from the ASP.NET API
        and shows each bowler&apos;s team and contact/address details.
      </p>
    </header>
  );
}

export default Heading;
